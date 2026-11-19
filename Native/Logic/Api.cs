using Sundex.Reactive;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Musicrain.Core;
using Musicrain.Stores;

namespace Musicrain.Logic;

/// <summary>requests/*.ts. One HttpClient and the same error envelope everywhere.</summary>
public static class Api
{
    public static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };

    public static string Base => App.ApiUrl;

    /// <summary>The path that API's own origin serves from: a playlist's cover comes as a path under it.</summary>
    public static string Origin => Base.EndsWith("/Audio") ? Base[..^"/Audio".Length] : Base;

    public static string WsUrl(string path)
    {
        var url = Base + path;
        return url.StartsWith("https") ? "wss" + url[5..] : "ws" + url[4..];
    }

    public static string Escape(string value) => Uri.EscapeDataString(value);

    public static async Task<HttpResponseMessage> Send(HttpMethod method, string url, object? json = null, string? token = null,
        IReadOnlyDictionary<string, string>? headers = null, HttpContent? content = null, CancellationToken cancel = default,
        HttpCompletionOption completion = HttpCompletionOption.ResponseContentRead)
    {
        using var request = new HttpRequestMessage(method, url);
        if (token != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (headers != null)
            foreach (var (key, value) in headers)
                request.Headers.TryAddWithoutValidation(key, value);
        if (json != null) request.Content = JsonContent.Create(json, json.GetType(), options: Json.Options);
        else if (content != null) request.Content = content;
        return await Http.SendAsync(request, completion, cancel);
    }

    public static async Task<string> ErrorOf(HttpResponseMessage response, string? service = null)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<JsonElement>();
            if (payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty("error", out var error))
            {
                if (error.ValueKind == JsonValueKind.String) return error.GetString()!;
                if (error.ValueKind == JsonValueKind.Object && error.TryGetProperty("message", out var message))
                    return message.GetString() ?? "";
            }
        }
        catch
        {
            // No envelope, then: the status is all there is to say.
        }

        return $"The {service ?? "audio"} service returned {(int)response.StatusCode}.";
    }

    public static async Task<T?> GetJson<T>(string path, string? token = null, CancellationToken cancel = default,
        IReadOnlyDictionary<string, string>? headers = null)
    {
        using var response = await Send(HttpMethod.Get, Base + path, token: token, cancel: cancel, headers: headers);
        if (!response.IsSuccessStatusCode) throw new AudioApiError(await ErrorOf(response), (int)response.StatusCode);
        if (response.Content.Headers.ContentLength == 0 || (int)response.StatusCode == 204) return default;
        return await response.Content.ReadFromJsonAsync<T>(Json.Options, cancel);
    }

    /// <summary>streamJson: yields each top-level object as its closing brace lands.</summary>
    public static async IAsyncEnumerable<T> StreamJson<T>(Stream body, [EnumeratorCancellation] CancellationToken cancel = default)
    {
        var decoder = Encoding.UTF8.GetDecoder();
        var bytes = new byte[8192];
        var chars = new char[8192 * 2];
        var buffer = new StringBuilder();
        var cursor = 0;
        var start = -1;
        var depth = 0;
        var inString = false;
        var escaped = false;

        while (true)
        {
            var read = await body.ReadAsync(bytes, cancel);
            var decoded = decoder.GetChars(bytes, 0, read, chars, 0, read == 0);
            buffer.Append(chars, 0, decoded);

            while (cursor < buffer.Length)
            {
                var character = buffer[cursor++];
                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (character == '\\') escaped = true;
                    else if (character == '"') inString = false;
                }
                else if (character == '"')
                {
                    inString = true;
                }
                else if (character == '{')
                {
                    if (depth++ == 0) start = cursor - 1;
                }
                else if (character == '}' && --depth == 0)
                {
                    var json = buffer.ToString(start, cursor - start);
                    yield return JsonSerializer.Deserialize<T>(json, Json.Options)!;
                    buffer.Remove(0, cursor);
                    cursor = 0;
                    start = -1;
                }
            }

            if (read == 0) yield break;
        }
    }

    public static async IAsyncEnumerable<SearchResult> Results(string path, [EnumeratorCancellation] CancellationToken cancel = default)
    {
        using var response = await Send(HttpMethod.Get, Base + path, cancel: cancel, completion: HttpCompletionOption.ResponseHeadersRead);
        if (!response.IsSuccessStatusCode) throw new AudioApiError(await ErrorOf(response), (int)response.StatusCode);
        await using var body = await response.Content.ReadAsStreamAsync(cancel);
        await foreach (var result in StreamJson<SearchResult>(body, cancel)) yield return result;
    }
}

public static class Songs
{
    private static string RandomPath(int count, double? youTube, double? deezer)
    {
        var query = $"/RandomResults?count={count}";
        if (youTube != null) query += "&youTubeShare=" + youTube.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (deezer != null) query += "&deezerShare=" + deezer.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        return query;
    }

    public static async Task<List<SearchResult>> Random(int count = 30, double? youTube = null, double? deezer = null, CancellationToken cancel = default) =>
        await Api.GetJson<List<SearchResult>>(RandomPath(count, youTube, deezer), cancel: cancel) ?? [];

    public static IAsyncEnumerable<SearchResult> StreamRandom(int count = 30, double? youTube = null, double? deezer = null, CancellationToken cancel = default) =>
        Api.Results(RandomPath(count, youTube, deezer), cancel);

    public static IAsyncEnumerable<SearchResult> ArtistLocal(string term, CancellationToken cancel = default) => Api.Results($"/Artist/Local?term={Api.Escape(term)}", cancel);
    public static IAsyncEnumerable<SearchResult> ArtistDeezer(string term, CancellationToken cancel = default) => Api.Results($"/Artist/Deezer?term={Api.Escape(term)}", cancel);
    public static IAsyncEnumerable<SearchResult> ArtistYouTube(string term, CancellationToken cancel = default) => Api.Results($"/Artist/YouTube?term={Api.Escape(term)}", cancel);

    public static IAsyncEnumerable<SearchResult> Album(string artist, string album, CancellationToken cancel = default) =>
        Api.Results($"/Album?artist={Api.Escape(artist)}&album={Api.Escape(album)}", cancel);

    public static IAsyncEnumerable<SearchResult> Search(string term, CancellationToken cancel = default) => Api.Results($"/Search?query={Api.Escape(term)}", cancel);

    public static async Task<List<SearchResult>> SearchAll(string term, CancellationToken cancel = default) =>
        await Api.GetJson<List<SearchResult>>($"/Search?query={Api.Escape(term)}", cancel: cancel) ?? [];

    public static Task<QueryResolution?> FindQueryType(string query, CancellationToken cancel = default) =>
        Api.GetJson<QueryResolution>($"/FindQueryType?query={Api.Escape(query)}", cancel: cancel);

    public static bool IsPlaylist(QueryResolution resolution) => resolution.Kind is "youtubePlaylist" or "spotifyPlaylist" or "deezerPlaylist";

    public static Task<BrowseLevel?> Browse(string path, CancellationToken cancel = default) => Api.GetJson<BrowseLevel>($"/Browse?path={Api.Escape(path)}", cancel: cancel);

    public static async Task<List<SearchResult>> BrowseTracks(string path, CancellationToken cancel = default) =>
        await Api.GetJson<List<SearchResult>>($"/Browse/Tracks?path={Api.Escape(path)}", cancel: cancel) ?? [];

    public static async Task<LocalVariant?> LocalVariantOf(SearchResult song, CancellationToken cancel = default)
    {
        if (!song.Id.StartsWith("yt://")) return null;
        var query = $"name={Api.Escape(song.Name ?? "")}&artist={Api.Escape(song.Artist ?? "")}&duration={song.Duration}";
        return await Api.GetJson<LocalVariant>($"/Local/Variant?{query}", cancel: cancel);
    }

    public static string DownloadUrl(string id) => $"{Api.Base}/Download/{Quality.Codec.Peek}/{Quality.Bitrate.Peek}?id={Api.Escape(id)}";

    private static readonly HashSet<string> Preloaded = [];

    /// <summary>Fire and forget: a preload that fails is a track that starts as slowly as it used to.</summary>
    public static void Preload(string id)
    {
        var path = $"/Preload/{Quality.Codec.Peek}/{Quality.Bitrate.Peek}?id={Api.Escape(id)}";
        if (!Preloaded.Add(path)) return;
        _ = Task.Run(async () =>
        {
            try
            {
                using var response = await Api.Http.GetAsync(Api.Base + path);
            }
            catch
            {
                Preloaded.Remove(path);
            }
        });
    }

    public static async Task<Lyrics?> GetLyrics(string id, CancellationToken cancel)
    {
        using var response = await Api.Send(HttpMethod.Get, $"{Api.Base}/Lyrics/Get?id={Api.Escape(id)}", cancel: cancel);
        if ((int)response.StatusCode == 204) return null;
        if (!response.IsSuccessStatusCode) throw new AudioApiError(await Api.ErrorOf(response), (int)response.StatusCode);
        return await response.Content.ReadFromJsonAsync<Lyrics>(Json.Options, cancel);
    }

    public static async Task<Room> CreateRoom()
    {
        using var response = await Api.Send(HttpMethod.Post, $"{Api.Base}/Multiplayer/CreateRoom");
        if (!response.IsSuccessStatusCode)
            throw new AudioApiError($"Could not start a room — the audio service returned {(int)response.StatusCode}.", (int)response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Room>(Json.Options))!;
    }

    public static string RoomLabel(Room room) => room.Name.Trim();
    public static bool IsUnnamed(Room room) => RoomLabel(room) == room.RoomID;
}

public static class Accounts
{
    private static async Task<T?> Do<T>(HttpMethod method, string path, object? json = null, string? token = null)
    {
        using var response = await Api.Send(method, $"{Api.Base}/Accounts{path}", json, token);
        if (!response.IsSuccessStatusCode) throw new AudioApiError(await Api.ErrorOf(response), (int)response.StatusCode);
        if ((int)response.StatusCode == 204 || response.Content.Headers.ContentLength == 0) return default;
        return await response.Content.ReadFromJsonAsync<T>(Json.Options);
    }

    private static object Credentials(string username, string password) => new { username, password };

    public static async Task<Session> Register(string username, string password) => (await Do<Session>(HttpMethod.Post, "/Register", Credentials(username, password)))!;
    public static async Task<Session> Login(string username, string password) => (await Do<Session>(HttpMethod.Post, "/Login", Credentials(username, password)))!;
    public static async Task<Me> GetMe(string token) => (await Do<Me>(HttpMethod.Get, "/Me", token: token))!;
    public static Task Logout(string token) => Do<object>(HttpMethod.Post, "/Logout", token: token);
    public static async Task<SavedSettings> GetSettings(string token) => (await Do<SavedSettings>(HttpMethod.Get, "/Settings", token: token))!;
    public static Task PatchSettings(string token, Dictionary<string, JsonElement> patch) => Do<SavedSettings>(HttpMethod.Patch, "/Settings", patch, token);
    public static async Task<int> SignOutEverywhere(string token) => (await Do<JsonElement>(HttpMethod.Post, "/SignOutEverywhere", token: token)).GetProperty("revoked").GetInt32();
    public static async Task<Session> ChangePassword(string token, string current, string password) => (await Do<Session>(HttpMethod.Post, "/Password", new { current, password }, token))!;
    public static async Task<string> Rename(string token, string username, string password) => (await Do<JsonElement>(HttpMethod.Post, "/Rename", new { username, password }, token)).GetProperty("username").GetString()!;
    public static Task Delete(string token, string password) => Do<object>(HttpMethod.Post, "/Delete", new { password }, token);
    public static async Task<List<string>> Friends(string token) => await Do<List<string>>(HttpMethod.Get, "/Friends", token: token) ?? [];
    public static Task Unfriend(string token, string username) => Do<object>(HttpMethod.Delete, $"/Friends/{Api.Escape(username)}", token: token);
    public static async Task<Invite> OpenInvite(string token) => (await Do<Invite>(HttpMethod.Post, "/Invite", token: token))!;
    public static async Task<Invite> CurrentInvite(string token) => (await Do<Invite>(HttpMethod.Get, "/Invite", token: token))!;
    public static Task EndInvite(string token) => Do<object>(HttpMethod.Delete, "/Invite", token: token);
    public static async Task<InvitePeek> PeekInvite(string code) => (await Do<InvitePeek>(HttpMethod.Get, $"/Invite/{Api.Escape(code)}"))!;
    public static async Task<AcceptAnswer> AcceptInvite(string token, string code) => (await Do<AcceptAnswer>(HttpMethod.Post, "/Invite/Accept", new { code }, token))!;
}

public static class Playlists
{
    private static async Task<T?> Do<T>(HttpMethod method, string path, object? json = null, string? token = null, HttpContent? content = null)
    {
        using var response = await Api.Send(method, $"{Api.Base}/Playlists{path}", json, token, content: content);
        if (!response.IsSuccessStatusCode)
        {
            Account.Reject((int)response.StatusCode);
            throw new AudioApiError(await Api.ErrorOf(response), (int)response.StatusCode);
        }

        if ((int)response.StatusCode == 204 || response.Content.Headers.ContentLength == 0) return default;
        return await response.Content.ReadFromJsonAsync<T>(Json.Options);
    }

    public static async Task<List<PlaylistSummary>> Public() => await Do<List<PlaylistSummary>>(HttpMethod.Get, "/Public") ?? [];
    public static async Task<List<PlaylistSummary>> Friends(string token) => await Do<List<PlaylistSummary>>(HttpMethod.Get, "/Friends", token: token) ?? [];
    public static async Task<List<PlaylistSummary>> Mine(string token) => await Do<List<PlaylistSummary>>(HttpMethod.Get, "/Mine", token: token) ?? [];
    public static async Task<Playlist> Get(string id, string? token) => (await Do<Playlist>(HttpMethod.Get, $"/{Api.Escape(id)}", token: token))!;
    public static async Task<Playlist> Create(string token, PlaylistEdit edit) => (await Do<Playlist>(HttpMethod.Post, "", edit, token))!;
    public static async Task<Playlist> Patch(string token, string id, PlaylistEdit edit) => (await Do<Playlist>(HttpMethod.Patch, $"/{Api.Escape(id)}", edit, token))!;
    public static async Task<AppendAnswer> Append(string token, string id, SearchResult track) => (await Do<AppendAnswer>(HttpMethod.Post, $"/{Api.Escape(id)}/Tracks", track, token))!;
    public static Task Delete(string token, string id) => Do<object>(HttpMethod.Delete, $"/{Api.Escape(id)}", token: token);

    public static async Task<string> UploadCover(string token, string id, string path)
    {
        using var body = new MultipartFormDataContent();
        var file = new ByteArrayContent(await File.ReadAllBytesAsync(path));
        file.Headers.ContentType = new MediaTypeHeaderValue(Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "image/jpeg"
        });
        body.Add(file, "file", Path.GetFileName(path));
        var answer = await Do<JsonElement>(HttpMethod.Put, $"/{Api.Escape(id)}/Cover", token: token, content: body);
        return answer.GetProperty("coverUrl").GetString()!;
    }
}

public static class HistoryApi
{
    private const string DeviceKey = "musicrain.device-id";

    public static string DeviceId()
    {
        var stored = Storage.Get(DeviceKey);
        if (stored != null) return stored;
        var made = Guid.NewGuid().ToString();
        Storage.Set(DeviceKey, made);
        return made;
    }

    private static Dictionary<string, string> Headers => new() { ["X-Device-Id"] = DeviceId() };

    /// <summary>Answers the status rather than throwing: the outbox decides what each one means, and a network failure is 0.</summary>
    public static async Task<int> PutPlay(string id, PlayBody body, string? token)
    {
        try
        {
            using var response = await Api.Send(HttpMethod.Put, $"{Api.Base}/History/Plays/{id}", body, token, Headers);
            return (int)response.StatusCode;
        }
        catch
        {
            return 0;
        }
    }

    public static async Task<HistoryPage> List(string? token, string? before, int limit = 50)
    {
        var query = $"?limit={limit}" + (before != null ? $"&before={Api.Escape(before)}" : "");
        return (await Api.GetJson<HistoryPage>($"/History{query}", token, headers: Headers))!;
    }

    public static async Task<List<RecentPlay>> Recent(string? token, int limit = 12) =>
        await Api.GetJson<List<RecentPlay>>($"/History/Recent?limit={limit}", token, headers: Headers) ?? [];

    public static async Task Claim(string token)
    {
        using var response = await Api.Send(HttpMethod.Post, $"{Api.Base}/History/Claim", token: token, headers: Headers);
    }

    public static async Task<int> Clear(string? token)
    {
        using var response = await Api.Send(HttpMethod.Delete, $"{Api.Base}/History", token: token, headers: Headers);
        if (!response.IsSuccessStatusCode) throw new AudioApiError(await Api.ErrorOf(response, "history"), (int)response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("deleted").GetInt32();
    }

    public static async Task<Dictionary<string, SearchResult>> Resolve(IEnumerable<string> ids)
    {
        var unique = ids.Distinct().ToList();
        var answers = new Dictionary<string, SearchResult>();
        for (var chunk = 0; chunk * 50 < unique.Count; chunk++)
        {
            var query = string.Join('&', unique.Skip(chunk * 50).Take(50).Select(id => "id=" + Api.Escape(id)));
            var pairs = await Api.GetJson<List<Resolved>>($"/Resolve?{query}") ?? [];
            foreach (var pair in pairs) answers[pair.Id] = pair.Result;
        }

        return answers;
    }
}

/// <summary>staffCall: Dom's Staff routes, Oko's gateway and Lirika all want the same token and the same error handling.</summary>
public static class Staff
{
    public static async Task<HttpResponseMessage> Raw(string url, HttpMethod? method = null, object? json = null, HttpCompletionOption completion = HttpCompletionOption.ResponseContentRead, CancellationToken cancel = default)
    {
        var token = Account.Token.Peek ?? throw new AudioApiError("Sign in first.", 401);
        var response = await Api.Send(method ?? HttpMethod.Get, url, json, token, completion: completion, cancel: cancel);
        if (response.IsSuccessStatusCode) return response;
        var message = await Api.ErrorOf(response);
        Account.Reject((int)response.StatusCode);
        var status = (int)response.StatusCode;
        response.Dispose();
        throw new AudioApiError(message, status);
    }

    public static async Task<T?> Call<T>(string url, HttpMethod? method = null, object? json = null, CancellationToken cancel = default)
    {
        using var response = await Raw(url, method, json, cancel: cancel);
        if ((int)response.StatusCode == 204 || response.Content.Headers.ContentLength == 0) return default;
        return await response.Content.ReadFromJsonAsync<T>(Json.Options, cancel);
    }

    private static string Route(string path = "") => $"{Api.Base}/Accounts/Staff{path}";

    public static Task Claim(string key) => Call<JsonElement>(Route("/Claim"), HttpMethod.Post, new { key });
    public static async Task<StaffList> List() => (await Call<StaffList>(Route()))!;
    public static async Task<StaffMember> Grant(string username, List<string> permissions) => (await Call<StaffMember>(Route($"/{Api.Escape(username)}"), HttpMethod.Put, new { permissions }))!;
    public static Task Demote(string username) => Call<JsonElement>(Route($"/{Api.Escape(username)}"), HttpMethod.Delete);
}

public static class AdminApi
{
    private static string Admin(string path) => $"{Api.Base}/Admin{path}";

    public static string Query(IEnumerable<KeyValuePair<string, string>>? parameters)
    {
        if (parameters == null) return "";
        var text = string.Join('&', parameters.Select(pair => $"{Api.Escape(pair.Key)}={Api.Escape(pair.Value)}"));
        return text == "" ? "" : "?" + text;
    }

    public static async Task<FleetSnapshot> Snapshot() => (await Staff.Call<FleetSnapshot>(Admin("/snapshot")))!;
    public static async Task<List<RequestRow>> Requests(string name) => await Staff.Call<List<RequestRow>>(Admin($"/requests/{Api.Escape(name)}")) ?? [];
    public static Task<T?> Read<T>(string name, string action, IEnumerable<KeyValuePair<string, string>>? parameters = null) => Staff.Call<T>(Admin($"/read/{Api.Escape(name)}/{Api.Escape(action)}{Query(parameters)}"));
    public static Task<T?> Act<T>(string name, string action, IEnumerable<KeyValuePair<string, string>>? parameters = null) => Staff.Call<T>(Admin($"/action/{Api.Escape(name)}/{Api.Escape(action)}{Query(parameters)}"), HttpMethod.Post);
    public static async Task<List<AuditEntry>> Audit() => await Staff.Call<List<AuditEntry>>(Admin("/audit")) ?? [];
    public static Task<HttpResponseMessage> Events(CancellationToken cancel) => Staff.Raw(Admin("/events"), completion: HttpCompletionOption.ResponseHeadersRead, cancel: cancel);
}

public static class Sse
{
    /// <summary>Server-sent events out of a response body, one (event, data) per frame.</summary>
    public static async IAsyncEnumerable<(string Event, string Data)> Read(Stream body, [EnumeratorCancellation] CancellationToken cancel = default)
    {
        using var reader = new StreamReader(body);
        var name = "";
        var data = new List<string>();
        while (await reader.ReadLineAsync(cancel) is { } line)
        {
            if (line == "")
            {
                if (data.Count > 0) yield return (name == "" ? "message" : name, string.Join('\n', data));
                name = "";
                data.Clear();
            }
            else if (!line.StartsWith(':'))
            {
                var colon = line.IndexOf(':');
                var field = colon < 0 ? line : line[..colon];
                var content = colon < 0 ? "" : line[(colon + 1)..];
                if (content.StartsWith(' ')) content = content[1..];
                if (field == "event") name = content;
                else if (field == "data") data.Add(content);
            }
        }
    }
}
