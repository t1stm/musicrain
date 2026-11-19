// A stand-in for the backend, for testing the native client without writing to production: every
// endpoint the client calls, in memory, from Backend/API.md and Backend/MULTIPLAYER_API.md. Audio is
// ffmpeg's sine in whatever codec was asked for, a second long per second of the track's length.
//
// dotnet run --project Tests/MockApi -- --urls http://localhost:5349
//
// Accounts: "owner" / "password1" is the owner, "admin" / "password1" holds dunav and studio, and
// anything else registers as an ordinary user. The administrator key is 64 a's.

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
var app = builder.Build();
app.UseWebSockets();

var web = new JsonSerializerOptions(JsonSerializerDefaults.Web);
var state = new Mock();

string Span(int seconds) => TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss\.fffffff");

JsonObject Track(string id, string name, string artist, string? album, int seconds) => new()
{
    ["id"] = id, ["name"] = name, ["artist"] = artist, ["album"] = album,
    ["contentUrl"] = $"http://localhost:5349/Audio/DownloadRaw?id={Uri.EscapeDataString(id)}.flac",
    ["duration"] = Span(seconds), ["thumbnailUrl"] = $"http://localhost:5349/Audio/Cover/Get?id={Uri.EscapeDataString(id)}"
};

var library = new List<JsonObject>();
string[] artists = ["Queen", "Сигнал", "Lili Ivanova", "Stone Sour", "Bach", "Daft Punk", "Щурците", "Portishead"];
for (var index = 0; index < 60; index++)
{
    var artist = artists[index % artists.Length];
    library.Add(Track($"audio://mock{index:000}", index % 7 == 0 ? $"Песен номер {index}" : $"Track number {index}", artist, index % 3 == 0 ? null : $"Album {index / 10}", 20 + index % 40));
}

library.Add(Track("audio://broken1", "Broken track", "Queen", null, 30));
var youtube = Enumerable.Range(0, 12).Select(index => Track($"yt://video{index:00}", $"YouTube hit {index} (Official Video)", artists[index % artists.Length], null, 30 + index)).ToList();
var deezer = Enumerable.Range(0, 12).Select(index => Track($"deezer://{index + 100}", $"Deezer tune {index}", artists[index % artists.Length], $"Deezer album {index / 4}", 40 + index)).ToList();
var everything = library.Concat(youtube).Concat(deezer).ToList();

JsonObject? Find(string id) => everything.FirstOrDefault(track => (string?)track["id"] == id);

async Task Stream(HttpContext context, IEnumerable<JsonObject> rows)
{
    // Arrays that arrive a row at a time, as the real ones do.
    context.Response.ContentType = "application/json";
    await context.Response.WriteAsync("[");
    var first = true;
    foreach (var row in rows)
    {
        if (!first) await context.Response.WriteAsync(",");
        first = false;
        await context.Response.WriteAsync(row.ToJsonString());
        await context.Response.Body.FlushAsync();
        await Task.Delay(5);
    }

    await context.Response.WriteAsync("]");
}

IResult Fail(string message, int status) => Results.Json(new { error = new { code = "mock", message } }, statusCode: status);

User? Who(HttpContext context)
{
    var header = context.Request.Headers.Authorization.ToString();
    return header.StartsWith("Bearer ") && state.Tokens.TryGetValue(header[7..], out var user) ? user : null;
}

JsonObject Summary(MockPlaylist playlist) => new()
{
    ["id"] = playlist.Id, ["name"] = playlist.Name, ["owner"] = playlist.Owner, ["visibility"] = playlist.Visibility,
    ["collaborators"] = new JsonArray(playlist.Collaborators.Select(collaborator => (JsonNode)collaborator!).ToArray()),
    ["trackCount"] = playlist.Tracks.Count,
    ["duration"] = Span(playlist.Tracks.Sum(track => (int)TimeSpan.Parse((string)track["duration"]!).TotalSeconds)),
    ["coverUrl"] = playlist.Cover,
    ["firstTrackId"] = playlist.Tracks.FirstOrDefault()?["id"]?.DeepClone(),
    ["firstTrackThumbnailUrl"] = playlist.Tracks.FirstOrDefault()?["thumbnailUrl"]?.DeepClone(),
    ["createdUtc"] = playlist.Created.ToString("O"), ["updatedUtc"] = playlist.Updated.ToString("O")
};

JsonObject Full(MockPlaylist playlist)
{
    var summary = Summary(playlist);
    summary["revision"] = playlist.Revision;
    summary["tracks"] = new JsonArray(playlist.Tracks.Select(track => (JsonNode)track.DeepClone()).ToArray());
    return summary;
}

bool CanSee(MockPlaylist playlist, User? user) => playlist.Visibility == "public" || (user != null && (playlist.Owner == user.Name || playlist.Collaborators.Contains(user.Name) || (playlist.Visibility == "friends" && user.Friends.Contains(playlist.Owner))));
bool CanEdit(MockPlaylist playlist, User? user) => user != null && (playlist.Owner == user.Name || playlist.Collaborators.Contains(user.Name));

var audio = app.MapGroup("/Audio");
List<string> AllPermissions = ["accounts", "playlists", "rooms", "library", "caches", "dunav", "bot", "studio"];

// ── Songs ──────────────────────────────────────────────────────────────────────────────────────

audio.MapGet("/RandomResults", async (HttpContext context, int? count, double? youTubeShare, double? deezerShare) =>
{
    // A hero that always has a library copy, so the variant prompt can be reached on purpose.
    if (count == 1 && youTubeShare > 0)
    {
        await Stream(context, [youtube[1]]);
        return;
    }

    var random = new Random();
    var picked = Enumerable.Range(0, count ?? 30).Select(_ =>
    {
        var roll = random.NextDouble();
        var pool = roll < (youTubeShare ?? 0) ? youtube : roll < (youTubeShare ?? 0) + (deezerShare ?? 0) ? deezer : library;
        return pool[random.Next(pool.Count)];
    }).ToList();
    await Stream(context, picked);
});

audio.MapGet("/Search", async (HttpContext context, string query) =>
    await Stream(context, everything.Where(track => ((string?)track["name"] + " " + (string?)track["artist"]).Contains(query, StringComparison.OrdinalIgnoreCase) || query.Length < 2).Take(40)));

audio.MapGet("/Artist/Local", async (HttpContext context, string term) => await Stream(context, library.Where(track => (string?)track["artist"] == term)));
audio.MapGet("/Artist/Deezer", async (HttpContext context, string term) => await Stream(context, deezer.Where(track => (string?)track["artist"] == term)));
audio.MapGet("/Artist/YouTube", async (HttpContext context, string term) => await Stream(context, youtube.Where(track => (string?)track["artist"] == term)));
audio.MapGet("/Album", async (HttpContext context, string artist, string album) => await Stream(context, library.Where(track => (string?)track["artist"] == artist && (string?)track["album"] == album)));

audio.MapGet("/FindQueryType", (string query) =>
{
    if (query.Contains("playlist")) return Results.Json(new { kind = "youtubePlaylist", query = "track", result = (object?)null, playlistId = "PL1" }, web);
    if (Find(query) is { } track) return Results.Json(new JsonObject { ["kind"] = "track", ["query"] = query, ["result"] = track.DeepClone() });
    if (query.Contains("youtu")) return Results.Json(new JsonObject { ["kind"] = "track", ["query"] = query, ["result"] = youtube[0].DeepClone() });
    return Results.Json(new { kind = "search", query, result = (object?)null, playlistId = (string?)null }, web);
});

audio.MapGet("/Browse", (string? path) =>
{
    path ??= "";
    if (path == "")
        return Results.Json(new JsonObject
        {
            ["path"] = "",
            ["folders"] = new JsonArray(artists.Select(artist => (JsonNode)new JsonObject { ["name"] = artist, ["path"] = artist, ["songs"] = library.Count(track => (string?)track["artist"] == artist) }).ToArray()),
            ["files"] = new JsonArray(library[0].DeepClone())
        });
    return Results.Json(new JsonObject
    {
        ["path"] = path,
        ["folders"] = new JsonArray(),
        ["files"] = new JsonArray(library.Where(track => (string?)track["artist"] == path).Select(track => (JsonNode)track.DeepClone()).ToArray())
    });
});

audio.MapGet("/Browse/Tracks", async (HttpContext context, string path) => await Stream(context, library.Where(track => (string?)track["artist"] == path)));

audio.MapGet("/Local/Variant", (string? name) =>
{
    if (name?.Contains("hit 1") != true && name?.Contains("hit 3") != true) return Results.NoContent();
    return Results.Json(new JsonObject
    {
        ["match"] = "variant", ["score"] = 0.9, ["durationDeltaSeconds"] = -5,
        ["youTubeTags"] = new JsonArray("live"), ["libraryTags"] = new JsonArray(), ["result"] = library[1].DeepClone()
    });
});

audio.MapGet("/Resolve", (HttpContext context) =>
{
    var pairs = context.Request.Query["id"].Select(id => Find(id ?? "")).Where(track => track != null).Select(track => (JsonNode)new JsonObject { ["id"] = track!["id"]!.DeepClone(), ["result"] = track.DeepClone() });
    return Results.Json(new JsonArray(pairs.ToArray()));
});

audio.MapGet("/Cover/Get", (string? url, string? id, int? size) =>
{
    id = url ?? id ?? "";
    // A flat colour per id: enough to see that the right cover landed where it belongs.
    var hash = (uint)id.Aggregate(17, (accumulated, character) => accumulated * 31 + character);
    return Results.Bytes(Mock.Bitmap(8, (byte)(hash & 255), (byte)((hash >> 8) & 255), (byte)((hash >> 16) & 255)), "image/bmp");
});

audio.MapGet("/Preload/{codec}/{bitrate}", () => Results.Ok());

audio.MapGet("/Download/{codec}/{bitrate}", async (HttpContext context, string codec, int bitrate, string id) =>
{
    var track = Find(id);
    if (track == null || id.Contains("broken"))
    {
        context.Response.StatusCode = 404;
        return;
    }

    var seconds = (int)TimeSpan.Parse((string)track["duration"]!).TotalSeconds;
    var (format, encoder) = codec switch
    {
        "Opus" => ("ogg", "libopus"), "Vorbis" => ("ogg", "libvorbis"), "FLAC" => ("flac", "flac"), "MP3" => ("mp3", "libmp3lame"), _ => ("adts", "aac")
    };
    var frequency = 220 + (uint)id.GetHashCode() % 440;
    var start = new ProcessStartInfo("ffmpeg") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-f", "lavfi", "-i", $"sine=frequency={frequency}:duration={seconds}:sample_rate=48000", "-ac", "2", "-c:a", encoder, "-b:a", $"{bitrate}k", "-f", format, "pipe:1" })
        start.ArgumentList.Add(arg);
    using var process = Process.Start(start)!;
    _ = process.StandardError.ReadToEndAsync();
    context.Response.ContentType = "audio/" + format;
    try
    {
        await process.StandardOutput.BaseStream.CopyToAsync(context.Response.Body, context.RequestAborted);
    }
    catch (OperationCanceledException)
    {
        process.Kill();
    }
});

audio.MapGet("/DownloadRaw", () => Results.Bytes(new byte[1024], "application/octet-stream"));

audio.MapGet("/Lyrics/Get", (string id) =>
{
    var track = Find(id);
    if (track == null || id.EndsWith('1')) return Results.NoContent();
    var seconds = (int)TimeSpan.Parse((string)track["duration"]!).TotalSeconds;
    // Every fifth line is blank and the last one is too, as Lrclib sends them for instrumental breaks.
    var lines = new JsonArray(Enumerable.Range(0, seconds / 3).Select(index => (JsonNode)new JsonObject { ["at"] = index * 3.0, ["text"] = index % 5 == 4 || index == seconds / 3 - 1 ? "" : $"Line {index + 1} of the words, long enough to read" }).ToArray());
    return Results.Json(new JsonObject { ["type"] = "Synchronized", ["source"] = "Mock", ["lines"] = lines, ["text"] = "words", ["matched"] = null });
});

// ── Accounts ───────────────────────────────────────────────────────────────────────────────────

var accounts = audio.MapGroup("/Accounts");

IResult SessionOf(User user)
{
    var token = Guid.NewGuid().ToString("N");
    state.Tokens[token] = user;
    return Results.Json(new { username = user.Name, token, expiresUtc = DateTimeOffset.UtcNow.AddDays(30) }, web);
}

accounts.MapPost("/Register", async (HttpContext context) =>
{
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    var name = (string?)body?["username"] ?? "";
    var password = (string?)body?["password"] ?? "";
    if (name.Length < 3) return Fail("That username is too short.", 400);
    if (password.Length < 8) return Fail("A password needs at least 8 characters.", 400);
    if (state.Users.ContainsKey(name)) return Fail("That username is taken.", 409);
    var user = new User(name, password);
    state.Users[name] = user;
    return SessionOf(user);
});

accounts.MapPost("/Login", async (HttpContext context) =>
{
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    return state.Users.TryGetValue((string?)body?["username"] ?? "", out var user) && user.Password == (string?)body?["password"]
        ? SessionOf(user)
        : Fail("Wrong username or password.", 401);
});

accounts.MapGet("/Me", (HttpContext context) => Who(context) is { } user
    ? Results.Json(new { id = user.Name, username = user.Name, createdUtc = user.Created, expiresUtc = DateTimeOffset.UtcNow.AddDays(30), role = user.Role, permissions = user.Role == "owner" ? AllPermissions : user.Permissions }, web)
    : Fail("Sign in first.", 401));

accounts.MapPost("/Logout", (HttpContext context) =>
{
    state.Tokens.TryRemove(context.Request.Headers.Authorization.ToString().Replace("Bearer ", ""), out _);
    return Results.NoContent();
});

accounts.MapGet("/Settings", (HttpContext context) => Who(context) is { } user
    ? Results.Json(new JsonObject { ["settings"] = user.Settings.DeepClone(), ["updatedUtc"] = DateTimeOffset.UtcNow.ToString("O") })
    : Fail("Sign in first.", 401));

accounts.MapMethods("/Settings", ["PATCH"], async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var patch = await context.Request.ReadFromJsonAsync<JsonObject>();
    foreach (var (key, value) in patch!) user.Settings[key] = value?.DeepClone();
    return Results.Json(new JsonObject { ["settings"] = user.Settings.DeepClone(), ["updatedUtc"] = DateTimeOffset.UtcNow.ToString("O") });
});

accounts.MapPost("/SignOutEverywhere", (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var mine = context.Request.Headers.Authorization.ToString().Replace("Bearer ", "");
    var others = state.Tokens.Where(pair => pair.Value == user && pair.Key != mine).Select(pair => pair.Key).ToList();
    foreach (var token in others) state.Tokens.TryRemove(token, out _);
    return Results.Json(new { revoked = others.Count });
});

accounts.MapPost("/Password", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    if ((string?)body?["current"] != user.Password) return Fail("That is not your password.", 403);
    var next = (string?)body?["password"] ?? "";
    if (next.Length < 8) return Fail("A password needs at least 8 characters.", 400);
    user.Password = next;
    return SessionOf(user);
});

accounts.MapPost("/Rename", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    if ((string?)body?["password"] != user.Password) return Fail("That is not your password.", 403);
    var next = (string?)body?["username"] ?? "";
    if (state.Users.ContainsKey(next)) return Fail("That username is taken.", 409);
    state.Users.TryRemove(user.Name, out _);
    user.Name = next;
    state.Users[next] = user;
    return Results.Json(new { username = next });
});

accounts.MapPost("/Delete", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    if ((string?)body?["password"] != user.Password) return Fail("That is not your password.", 403);
    state.Users.TryRemove(user.Name, out _);
    return Results.NoContent();
});

accounts.MapGet("/Friends", (HttpContext context) => Who(context) is { } user ? Results.Json(user.Friends) : Fail("Sign in first.", 401));

accounts.MapDelete("/Friends/{name}", (HttpContext context, string name) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    user.Friends.Remove(name);
    if (state.Users.TryGetValue(name, out var other)) other.Friends.Remove(user.Name);
    return Results.NoContent();
});

IResult InviteOf(InviteCode invite) => Results.Json(new { code = invite.Code, expiresUtc = invite.Expires, joined = invite.Joined }, web);

accounts.MapPost("/Invite", (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var invite = new InviteCode(Random.Shared.Next(10000000, 99999999).ToString(), user.Name, DateTimeOffset.UtcNow.AddMinutes(15));
    state.Invites[invite.Code] = invite;
    return InviteOf(invite);
});

accounts.MapGet("/Invite", (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var invite = state.Invites.Values.FirstOrDefault(code => code.Owner == user.Name && code.Expires > DateTimeOffset.UtcNow);
    return invite != null ? InviteOf(invite) : Fail("No code.", 404);
});

accounts.MapDelete("/Invite", (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    foreach (var invite in state.Invites.Values.Where(code => code.Owner == user.Name).ToList()) state.Invites.TryRemove(invite.Code, out _);
    return Results.NoContent();
});

accounts.MapGet("/Invite/{code}", (string code) =>
    state.Invites.TryGetValue(code.Replace("-", "").ToUpperInvariant(), out var invite) && invite.Expires > DateTimeOffset.UtcNow
        ? Results.Json(new { username = invite.Owner, expiresUtc = invite.Expires }, web)
        : Fail("That code ran out.", 404));

accounts.MapPost("/Invite/Accept", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    var code = ((string?)body?["code"] ?? "").Replace("-", "").ToUpperInvariant();
    if (!state.Invites.TryGetValue(code, out var invite) || invite.Expires <= DateTimeOffset.UtcNow) return Fail("That code ran out.", 404);
    if (invite.Owner == user.Name) return Fail("That's your own code.", 400);
    var already = user.Friends.Contains(invite.Owner);
    if (!already)
    {
        user.Friends.Add(invite.Owner);
        state.Users[invite.Owner].Friends.Add(user.Name);
        invite.Joined.Add(user.Name);
    }

    return Results.Json(new { username = invite.Owner, alreadyFriends = already }, web);
});

// ── Staff ──────────────────────────────────────────────────────────────────────────────────────

var permissions = new (string Name, string Description)[]
{
    ("accounts", "Rename, sign out, reset and delete accounts."),
    ("playlists", "Rename, hide and delete anyone's playlists."),
    ("rooms", "Remove listeners and close rooms."),
    ("library", "Edit songs, rescan the library."),
    ("caches", "Evict, promote and forget cached tracks."),
    ("dunav", "Evict what the file cache holds."),
    ("bot", "Set the Discord bot's status."),
    ("studio", "Use the lyrics studio.")
};

object MemberOf(User user) => new { username = user.Name, role = user.Role, permissions = user.Role == "owner" ? permissions.Select(permission => permission.Name).ToList() : user.Permissions };

accounts.MapPost("/Staff/Claim", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    if ((string?)body?["key"] != new string('a', 64) || state.KeyUsed) return Fail("That key does not work.", 403);
    state.KeyUsed = true;
    user.Role = "admin";
    return Results.Json(new { ok = true });
});

accounts.MapGet("/Staff", (HttpContext context) =>
{
    if (Who(context)?.Role != "owner") return Fail("Only the owner manages staff.", 403);
    return Results.Json(new
    {
        permissions = permissions.Select(permission => new { name = permission.Name, description = permission.Description }),
        staff = state.Users.Values.Where(user => user.Role != null).Select(MemberOf),
        keyWaiting = !state.KeyUsed
    }, web);
});

accounts.MapPut("/Staff/{name}", async (HttpContext context, string name) =>
{
    if (Who(context)?.Role != "owner") return Fail("Only the owner manages staff.", 403);
    if (!state.Users.TryGetValue(name, out var target)) return Fail("No such account.", 404);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    target.Role ??= "admin";
    target.Permissions = body!["permissions"]!.AsArray().Select(permission => (string)permission!).ToList();
    return Results.Json(MemberOf(target), web);
});

accounts.MapDelete("/Staff/{name}", (HttpContext context, string name) =>
{
    if (Who(context)?.Role != "owner") return Fail("Only the owner manages staff.", 403);
    if (state.Users.TryGetValue(name, out var target))
    {
        target.Role = null;
        target.Permissions = [];
    }

    return Results.NoContent();
});

// ── Playlists ──────────────────────────────────────────────────────────────────────────────────

var playlists = audio.MapGroup("/Playlists");

playlists.MapGet("/Public", () => Results.Json(state.Playlists.Values.Where(playlist => playlist.Visibility == "public").Select(Summary).ToList()));
playlists.MapGet("/Friends", (HttpContext context) => Who(context) is { } user
    ? Results.Json(state.Playlists.Values.Where(playlist => playlist.Visibility != "private" && user.Friends.Contains(playlist.Owner)).Select(Summary).ToList())
    : Fail("Sign in first.", 401));
playlists.MapGet("/Mine", (HttpContext context) => Who(context) is { } user
    ? Results.Json(state.Playlists.Values.Where(playlist => playlist.Owner == user.Name || playlist.Collaborators.Contains(user.Name)).Select(Summary).ToList())
    : Fail("Sign in first.", 401));

playlists.MapGet("/{id}", (HttpContext context, string id) =>
    state.Playlists.TryGetValue(id, out var playlist) && CanSee(playlist, Who(context)) ? Results.Json(Full(playlist)) : Fail("Not here.", 404));

playlists.MapPost("", async (HttpContext context) =>
{
    if (Who(context) is not { } user) return Fail("Sign in first.", 401);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    var playlist = new MockPlaylist(Guid.NewGuid().ToString("N"), (string?)body?["name"] ?? "Untitled", user.Name);
    if (body?["tracks"] is JsonArray tracks) playlist.Tracks = tracks.Select(track => track!.AsObject().DeepClone().AsObject()).ToList();
    state.Playlists[playlist.Id] = playlist;
    return Results.Json(Full(playlist));
});

playlists.MapMethods("/{id}", ["PATCH"], async (HttpContext context, string id) =>
{
    if (!state.Playlists.TryGetValue(id, out var playlist) || !CanEdit(playlist, Who(context))) return Fail("Not yours.", 403);
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    if (body?["revision"] is { } revision && (int)revision != playlist.Revision) return Fail("Someone else changed this playlist.", 409);
    if (body?["name"] is { } name && name.GetValueKind() == JsonValueKind.String) playlist.Name = (string)name!;
    if (body?["visibility"] is { } visibility && visibility.GetValueKind() == JsonValueKind.String) playlist.Visibility = (string)visibility!;
    if (body?["collaborators"] is JsonArray editors) playlist.Collaborators = editors.Select(editor => (string)editor!).ToList();
    // Only a change to the tracks moves the revision, as in API.md.
    if (body?["tracks"] is JsonArray tracks)
    {
        playlist.Tracks = tracks.Select(track => track!.AsObject().DeepClone().AsObject()).ToList();
        playlist.Revision++;
    }

    playlist.Updated = DateTimeOffset.UtcNow;
    return Results.Json(Full(playlist));
});

playlists.MapPost("/{id}/Tracks", async (HttpContext context, string id) =>
{
    if (!state.Playlists.TryGetValue(id, out var playlist) || !CanEdit(playlist, Who(context))) return Fail("Not yours.", 403);
    var track = await context.Request.ReadFromJsonAsync<JsonObject>();
    var added = playlist.Tracks.All(existing => (string?)existing["id"] != (string?)track?["id"]);
    if (added)
    {
        playlist.Tracks.Add(track!);
        playlist.Revision++;
    }

    return Results.Json(new JsonObject { ["added"] = added, ["playlist"] = Summary(playlist) });
});

playlists.MapPut("/{id}/Cover", async (HttpContext context, string id) =>
{
    if (!state.Playlists.TryGetValue(id, out var playlist) || !CanEdit(playlist, Who(context))) return Fail("Not yours.", 403);
    var form = await context.Request.ReadFormAsync();
    if (form.Files.Count == 0 && context.Request.ContentLength is null or 0) return Fail("No file.", 400);
    playlist.Cover = $"/Audio/Cover/Get?id=playlist-{playlist.Id}-{playlist.Revision}";
    return Results.Json(new { coverUrl = playlist.Cover, url = playlist.Cover });
});

playlists.MapDelete("/{id}", (HttpContext context, string id) =>
{
    if (!state.Playlists.TryGetValue(id, out var playlist) || Who(context)?.Name != playlist.Owner) return Fail("Not yours.", 403);
    state.Playlists.TryRemove(id, out _);
    return Results.NoContent();
});

// ── History ────────────────────────────────────────────────────────────────────────────────────

string HistoryKey(HttpContext context) => Who(context)?.Name ?? "device:" + context.Request.Headers["X-Device-Id"];

audio.MapPut("/History/Plays/{id}", async (HttpContext context, string id) =>
{
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    var plays = state.History.GetOrAdd(HistoryKey(context), _ => new ConcurrentDictionary<string, JsonObject>());
    body!["id"] = id;
    plays[id] = body;
    return Results.NoContent();
});

audio.MapGet("/History/Recent", (HttpContext context, int? limit) =>
{
    var plays = state.History.GetOrAdd(HistoryKey(context), _ => new ConcurrentDictionary<string, JsonObject>());
    return Results.Json(plays.Values.OrderByDescending(play => (string?)play["startedUtc"]).Take(limit ?? 12).Select(play => new { trackId = (string?)play["trackId"], startedUtc = (string?)play["startedUtc"] }), web);
});

audio.MapGet("/History", (HttpContext context, int? limit, string? before) =>
{
    var plays = state.History.GetOrAdd(HistoryKey(context), _ => new ConcurrentDictionary<string, JsonObject>());
    var rows = plays.Values.OrderByDescending(play => (string?)play["startedUtc"]).Where(play => before == null || string.CompareOrdinal((string?)play["startedUtc"], before) < 0).Take(limit ?? 50).ToList();
    return Results.Json(new JsonObject
    {
        ["plays"] = new JsonArray(rows.Select(play => (JsonNode)play.DeepClone()).ToArray()),
        ["next"] = rows.Count == (limit ?? 50) ? (string?)rows[^1]["startedUtc"] : null
    });
});

audio.MapPost("/History/Claim", () => Results.NoContent());

audio.MapDelete("/History", (HttpContext context) =>
{
    state.History.TryRemove(HistoryKey(context), out var plays);
    return Results.Json(new { deleted = plays?.Count ?? 0 });
});

// ── Rooms ──────────────────────────────────────────────────────────────────────────────────────

var multiplayer = audio.MapGroup("/Multiplayer");

multiplayer.MapPost("/CreateRoom", () =>
{
    var room = new MockRoom(Guid.NewGuid().ToString());
    state.Rooms[room.Id] = room;
    state.PublishRooms();
    return Results.Json(room.Public(), web);
});

// For the tests: a command as if someone else in the room had sent it.
multiplayer.MapPost("/Debug/{id}", async (string id, string text) =>
{
    if (!state.Rooms.TryGetValue(id, out var room)) return Results.NotFound();
    await room.Handle(null!, "Mock friend", text, found => Find(found), state);
    return Results.Ok();
});

multiplayer.Map("/Rooms", async (HttpContext context) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    state.Listeners[socket] = 0;
    await Mock.SendText(socket, state.RoomList());
    var buffer = new byte[256];
    try
    {
        while (socket.State == WebSocketState.Open && (await socket.ReceiveAsync(buffer, context.RequestAborted)).MessageType != WebSocketMessageType.Close)
        {
        }
    }
    catch (Exception exception) when (exception is OperationCanceledException or WebSocketException)
    {
    }

    state.Listeners.TryRemove(socket, out _);
});

multiplayer.Map("/Join", async (HttpContext context, string room, string? username) =>
{
    if (!context.WebSockets.IsWebSocketRequest || !Guid.TryParse(room, out _))
    {
        context.Response.StatusCode = 400;
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    if (!state.Rooms.TryGetValue(room, out var target))
    {
        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
        return;
    }

    var name = string.IsNullOrWhiteSpace(username) ? $"Anonymous {context.TraceIdentifier.Split(':')[0]}" : username;
    await target.Join(socket, name);
    var buffer = new byte[64 * 1024];
    var text = new StringBuilder();
    try
    {
        while (socket.State == WebSocketState.Open)
        {
            var frame = await socket.ReceiveAsync(buffer, context.RequestAborted);
            if (frame.MessageType == WebSocketMessageType.Close) break;
            text.Append(Encoding.UTF8.GetString(buffer, 0, frame.Count));
            if (!frame.EndOfMessage) continue;
            await target.Handle(socket, name, text.ToString(), id => Find(id), state);
            text.Clear();
        }
    }
    catch (Exception exception) when (exception is OperationCanceledException or WebSocketException)
    {
    }

    await target.Leave(socket, name);
});

// ── Admin ──────────────────────────────────────────────────────────────────────────────────────

var admin = audio.MapGroup("/Admin");
var audit = new List<JsonObject>();
var requestsLog = new List<JsonObject>();

object Service(string name, string? permission, object? snapshot, bool up = true) => new
{
    name, url = $"http://{name}.svc:8080", permission, up, snapshot = up ? snapshot : null, error = up ? null : "connection refused"
};

admin.MapGet("/snapshot", (HttpContext context) =>
{
    if (Who(context)?.Role == null) return Fail("This is for staff.", 403);
    var users = state.Users.Values.Select(user => new { username = user.Name, role = user.Role, createdUtc = user.Created, activeTokens = state.Tokens.Values.Count(track => track == user), friends = user.Friends.Count, playlists = state.Playlists.Values.Count(playlist => playlist.Owner == user.Name) }).ToList();
    var lists = state.Playlists.Values.Select(playlist => new { id = playlist.Id, name = playlist.Name, owner = playlist.Owner, visibility = playlist.Visibility, collaborators = playlist.Collaborators.Count, tracks = playlist.Tracks.Count, duration = Span(playlist.Tracks.Sum(track => (int)TimeSpan.Parse((string)track["duration"]!).TotalSeconds)), updatedUtc = playlist.Updated }).ToList();
    return Results.Json(new
    {
        at = DateTimeOffset.UtcNow,
        services = new[]
        {
            Service("dom", "accounts", new { adminKeyOutstanding = !state.KeyUsed, users, playlists = lists }),
            Service("dunav", "dunav", new
            {
                count = state.Dunav.Count, totalBytes = 1_400_000_000L, maxBytes = 4_000_000_000L, retentionMinutes = 60,
                entries = state.Dunav.Select(key => new { key, label = $"Cached {key}", bytes = 42_000_000L, state = key.EndsWith('1') ? "downloading" : "complete", contentType = "audio/ogg", expiresUtc = DateTimeOffset.UtcNow.AddMinutes(40) })
            }),
            Service("gaida-local", "library", new { service = "gaida-local", songs = library.Count, folders = artists.Length, withoutAlbum = library.Count(track => track["album"] == null), withoutArtist = 0, storage = "/data/music (1.2 TB free)", scanning = false }),
            Service("selo", "rooms", new
            {
                count = state.Rooms.Count,
                rooms = state.Rooms.Values.Select(room => new
                {
                    roomId = room.Id, name = room.Name,
                    users = room.Names().Select((name, index) => new { id = $"u{index}", username = (string?)name }),
                    player = new { current = room.Current(), queueLength = room.Queue.Count, currentIndex = room.Index, playing = room.Playing, positionSeconds = room.Position() }
                })
            }),
            Service("bot", "bot", new
            {
                api = "http://gaida-api:8080",
                accounts = new object[]
                {
                    new { name = "main", username = "musicrain#0001", master = true, guilds = 12, playing = 1, status = state.BotStatus },
                    new { name = "second", username = "musicrain2#0002", master = false, guilds = 3, playing = 0, status = (object?)null }
                },
                players = new[] { new { account = "main", guild = "The Guild", channel = "music", listeners = 4, track = "Track number 3", requester = "someone", queueLength = 9, currentIndex = 2, paused = false, elapsed = "00:01:12", length = "00:03:40", loop = "None" } },
                events = new[] { new { at = DateTimeOffset.UtcNow.AddMinutes(-3), kind = "play", account = "main", guild = "The Guild", channel = "music", user = "someone", detail = "Track number 3" } }
            }),
            Service("gaida-deezer", "caches", new { results = 400, count = 12, totalBytes = 3_000_000_000L, maxBytes = 8_000_000_000L, canDownload = false }),
            Service("gaida-youtube", "caches", new { results = 1200, downloads = 30, downloadBytes = 900_000_000L }),
            Service("gaida-spotify", "caches", new { results = 90, searchLimit = 20 }),
            Service("oko", null, new { uptime = 1234, note = "No view of its own: this shows as JSON." }),
            Service("textove", null, null, false)
        }
    }, web);
});

admin.MapGet("/requests/{name}", (HttpContext context, string name) =>
{
    if (Who(context)?.Role == null) return Fail("This is for staff.", 403);
    return Results.Json(Enumerable.Range(0, 20).Select(index => new { at = DateTimeOffset.UtcNow.AddSeconds(-index * 7), method = index % 3 == 0 ? "POST" : "GET", path = $"/Audio/Search?query=%D0%BF%D0%B5%D1%81%D0%B5%D0%BD{index}", status = index % 11 == 0 ? 500 : index % 5 == 0 ? 404 : 200, ms = 10.0 + index }), web);
});

admin.MapGet("/read/{name}/{action}", (HttpContext context, string name, string action, string? q, int? offset, int? take, bool? downloaded) =>
{
    if (Who(context)?.Role == null) return Fail("This is for staff.", 403);
    if (action == "library")
        return Results.Json(library.Where(track => string.IsNullOrEmpty(q) || ((string?)track["name"] + (string?)track["artist"]).Contains(q, StringComparison.OrdinalIgnoreCase)).Take(take ?? 200)
            .Select(track => new JsonObject
            {
                ["id"] = track["id"]!.DeepClone(),
                ["titles"] = new JsonArray(state.Edits.GetValueOrDefault((string)track["id"]!, (string)track["name"]!)),
                ["artists"] = new JsonArray(track["artist"]!.DeepClone()),
                ["album"] = track["album"]?.DeepClone(),
                ["duration"] = track["duration"]!.DeepClone(),
                ["location"] = "/data/music/" + (string?)track["artist"]
            }).ToList());

    var all = (name.Contains("deezer") ? deezer : name.Contains("youtube") ? youtube : library)
        .Where(track => !state.Forgotten.Contains((string)track["id"]!))
        .Where(track => string.IsNullOrEmpty(q) || ((string?)track["name"]).Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
    var filtered = downloaded == true ? all.Where((_, index) => index % 2 == 0).ToList() : all;
    var skip = offset ?? 0;
    var size = Math.Min(take ?? 100, 5);
    return Results.Json(new JsonObject
    {
        ["total"] = filtered.Count, ["offset"] = skip, ["take"] = size, ["top"] = 1000,
        ["rows"] = new JsonArray(filtered.Skip(skip).Take(size).Select((track, index) => (JsonNode)new JsonObject
        {
            ["id"] = track["id"]!.DeepClone(), ["name"] = track["name"]!.DeepClone(), ["artist"] = track["artist"]!.DeepClone(), ["album"] = track["album"]?.DeepClone(), ["duration"] = track["duration"]!.DeepClone(),
            ["format"] = index % 3 == 0 ? "flac" : index % 3 == 1 ? "mp3" : null, ["bytes"] = index % 3 == 2 ? null : 30_000_000, ["at"] = index % 3 == 2 ? null : 1_790_000_000
        }).ToArray())
    });
});

admin.MapPost("/action/{name}/{action}", (HttpContext context, string name, string action) =>
{
    if (Who(context) is not { Role: not null } user) return Fail("This is for staff.", 403);
    var needed = name switch { "dom" => "accounts", "dunav" => "dunav", "gaida-local" => "library", "selo" => "rooms", "bot" => "bot", "oko" or "textove" => "", _ => "caches" };
    var parameters = context.Request.QueryString.Value ?? "";
    var entry = new JsonObject { ["at"] = DateTimeOffset.UtcNow.ToString("O"), ["who"] = user.Name, ["target"] = name, ["action"] = action, ["parameters"] = Uri.UnescapeDataString(parameters.TrimStart('?')), ["status"] = 200, ["error"] = null };
    audit.Insert(0, entry);

    if (user.Role != "owner" && !user.Permissions.Contains(needed))
    {
        entry["status"] = 403;
        entry["error"] = $"Needs the {needed} permission";
        return Fail($"Needs the {needed} permission", 403);
    }

    var query = context.Request.Query;
    switch (action)
    {
        case "evict" when name == "dunav": state.Dunav.Remove(query["key"].ToString()); break;
        case "evict-all" when name == "dunav": state.Dunav.Clear(); break;
        case "forget": state.Forgotten.Add(query["id"].ToString()); break;
        case "delete-playlist": state.Playlists.TryRemove(query["id"].ToString(), out _); break;
        case "rename-playlist": state.Playlists[query["id"].ToString()].Name = query["name"].ToString(); break;
        case "set-playlist-public": state.Playlists[query["id"].ToString()].Visibility = query["isPublic"] == "true" ? "public" : "private"; break;
        case "close-room": state.Rooms.TryRemove(query["room"].ToString(), out _); state.PublishRooms(); break;
        case "set-status": state.BotStatus = new { presence = query["presence"].ToString(), activity = query["activity"] == "none" ? null : query["activity"].ToString(), text = query["text"].ToString(), url = (string?)query["url"] }; break;
        case "clear-status": state.BotStatus = null; break;
        case "edit-song":
            var id = query["id"].ToString();
            if (query["title"].Count > 0) state.Edits[id] = query["title"].ToString();
            var track = Find(id)!;
            return Results.Json(new JsonObject
            {
                ["id"] = id, ["titles"] = new JsonArray(query["title"].Count > 0 ? query["title"].Select(title => (JsonNode)title!).ToArray() : [state.Edits.GetValueOrDefault(id, (string)track["name"]!)]),
                ["artists"] = new JsonArray(query["artist"].Count > 0 ? query["artist"].Select(artist => (JsonNode)artist!).ToArray() : [track["artist"]!.DeepClone()]),
                ["album"] = query["album"].Count > 0 ? query["album"].ToString() : track["album"]?.DeepClone(), ["duration"] = track["duration"]!.DeepClone(), ["location"] = "/data/music"
            });
    }

    return Results.Json(new { ok = true });
});

admin.MapGet("/audit", (HttpContext context) => Who(context)?.Role != null ? Results.Json(audit) : Fail("This is for staff.", 403));

admin.MapGet("/events", async (HttpContext context) =>
{
    if (Who(context)?.Role == null)
    {
        context.Response.StatusCode = 403;
        return;
    }

    context.Response.ContentType = "text/event-stream";
    var index = 0;
    try
    {
        while (!context.RequestAborted.IsCancellationRequested)
        {
            index++;
            var item = new JsonObject
            {
                ["target"] = index % 2 == 0 ? "gaida-local" : "dunav",
                ["data"] = new JsonObject { ["status"] = index % 7 == 0 ? 500 : 200, ["method"] = "GET", ["path"] = $"/Audio/Search?query=%D0%BF%D0%B5%D1%81%D0%B5%D0%BD-{index}", ["ms"] = 12 + index % 40 }
            };
            await context.Response.WriteAsync($"event: activity\ndata: {item.ToJsonString()}\n\n", context.RequestAborted);
            await context.Response.Body.FlushAsync(context.RequestAborted);
            await Task.Delay(500, context.RequestAborted);
        }
    }
    catch (OperationCanceledException)
    {
    }
});

// ── Lirika ─────────────────────────────────────────────────────────────────────────────────────

var lirika = audio.MapGroup("/Lirika");

bool MayStudio(HttpContext context) => Who(context) is { } user && (user.Role == "owner" || user.Permissions.Contains("studio"));

lirika.MapGet("/knobs", (HttpContext context) =>
{
    if (!MayStudio(context)) return Fail("Needs the studio permission.", 403);
    return Results.Json(new JsonArray(
        new JsonObject { ["name"] = "language", ["label"] = "Language", ["hint"] = "What the words are in.", ["needs"] = new JsonArray(), ["default"] = "bg", ["choices"] = new JsonArray(new JsonObject { ["value"] = "bg", ["label"] = "Bulgarian" }, new JsonObject { ["value"] = "en", ["label"] = "English" }) },
        new JsonObject { ["name"] = "separate", ["label"] = "Separate vocals", ["hint"] = "Align against the voice alone.", ["needs"] = new JsonArray(), ["default"] = true, ["choices"] = new JsonArray(new JsonObject { ["value"] = true, ["label"] = "Yes" }, new JsonObject { ["value"] = false, ["label"] = "No" }) },
        new JsonObject { ["name"] = "strictness", ["label"] = "Strictness", ["hint"] = "How sure a line must be before it lands.", ["needs"] = new JsonArray("separate"), ["default"] = 0.5, ["min"] = 0, ["max"] = 1, ["step"] = 0.05 }));
});

lirika.MapGet("/text", (HttpContext context, string id) =>
{
    if (!MayStudio(context)) return Fail("Needs the studio permission.", 403);
    return Results.Json(new JsonObject
    {
        ["song"] = id,
        ["candidates"] = new JsonArray(new JsonObject { ["source"] = "textove", ["label"] = "textove: first hit", ["text"] = "First line of the song\nВтори ред на песента\nThird line of the song" }, new JsonObject { ["source"] = "lrclib", ["label"] = "lrclib", ["text"] = "Another\nwording" }),
        ["saved"] = state.Saved.GetValueOrDefault(id)
    });
});

lirika.MapGet("/link", (HttpContext context, string url) => MayStudio(context)
    ? Results.Json(new JsonObject { ["source"] = "link", ["label"] = "From the link", ["text"] = "Words from " + url, ["url"] = url })
    : Fail("Needs the studio permission.", 403));

lirika.MapGet("/stems", (HttpContext context, string id) => MayStudio(context)
    ? Results.Json(new JsonObject { ["stems"] = state.Generated.Contains(id) ? new JsonArray("lead", "vocals") : new JsonArray() })
    : Fail("Needs the studio permission.", 403));

lirika.MapGet("/stem", async (HttpContext context, string id, string kind) =>
{
    var start = new ProcessStartInfo("ffmpeg") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
    foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-f", "lavfi", "-i", $"sine=frequency={(kind == "lead" ? 880 : 660)}:duration=60:sample_rate=48000", "-ac", "2", "-f", "flac", "pipe:1" })
        start.ArgumentList.Add(arg);
    using var process = Process.Start(start)!;
    _ = process.StandardError.ReadToEndAsync();
    context.Response.ContentType = "audio/flac";
    await process.StandardOutput.BaseStream.CopyToAsync(context.Response.Body);
});

lirika.MapPost("/generate", async (HttpContext context) =>
{
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    var id = (string?)body?["id"] ?? "";
    var words = ((string?)body?["text"] ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
    context.Response.ContentType = "application/x-ndjson";

    async Task Line(JsonObject message)
    {
        await context.Response.WriteAsync(message.ToJsonString() + "\n");
        await context.Response.Body.FlushAsync();
    }

    await Line(new JsonObject { ["stage"] = "Separating the voices…" });
    await Task.Delay(1200);
    await Line(new JsonObject { ["stage"] = "Aligning the words…" });
    await Task.Delay(800);
    state.Generated.Add(id);
    var lines = words.Select((text, index) => (JsonNode)new JsonObject { ["start"] = index * 5.0, ["end"] = index * 5.0 + 4, ["text"] = text, ["flags"] = index == 1 ? new JsonArray("low confidence") : new JsonArray() }).ToArray();
    var lrc = "[re:mock]\n[#:edited:no]\n" + string.Join('\n', words.Select((text, index) => $"[{index * 5 / 60:00}:{index * 5 % 60:00}.00]{text}"));
    await Line(new JsonObject { ["result"] = new JsonObject { ["mode"] = "map", ["lrc"] = lrc, ["songFlags"] = new JsonArray("mock: nothing was really aligned"), ["log"] = "", ["lines"] = new JsonArray(lines) } });
});

lirika.MapPost("/save", async (HttpContext context) =>
{
    var body = await context.Request.ReadFromJsonAsync<JsonObject>();
    state.Saved[(string?)body?["id"] ?? ""] = (string?)body?["lrc"] ?? "";
    return Results.Json(new { lrc = "/data/music/mock.lrc", text = "/data/cache/mock.txt" });
});

// Seed: an owner, an admin with two permissions, a friend, and some playlists.
var owner = new User("owner", "password1") { Role = "owner" };
var second = new User("admin", "password1") { Role = "admin", Permissions = ["dunav", "studio"] };
var friend = new User("friend", "password1");
owner.Friends.Add("friend");
friend.Friends.Add("owner");
foreach (var user in new[] { owner, second, friend }) state.Users[user.Name] = user;
foreach (var (name, by, visibility, count) in new[] { ("Road trip", "owner", "public", 12), ("Late nights", "owner", "friends", 5), ("Secret", "owner", "private", 3), ("Everybody's mix", "friend", "public", 120), ("Between us", "friend", "friends", 8) })
{
    var playlist = new MockPlaylist(Guid.NewGuid().ToString("N"), name, by) { Visibility = visibility };
    playlist.Tracks = library.Take(count).Select(track => track.DeepClone().AsObject()).ToList();
    if (name == "Everybody's mix") playlist.Tracks = Enumerable.Range(0, count).Select(index => library[index % library.Count].DeepClone().AsObject()).ToList();
    state.Playlists[playlist.Id] = playlist;
}

foreach (var name in new[] { "Listening Party", "Friday mix" })
{
    var room = new MockRoom(Guid.NewGuid().ToString()) { Name = name };
    state.Rooms[room.Id] = room;
}

var empty = new MockRoom(Guid.NewGuid().ToString());
state.Rooms[empty.Id] = empty;

app.Run();

internal sealed class User(string name, string password)
{
    public string Name = name;
    public string Password = password;
    public string? Role;
    public List<string> Permissions = [];
    public readonly List<string> Friends = [];
    public readonly JsonObject Settings = new();
    public readonly DateTimeOffset Created = DateTimeOffset.UtcNow.AddDays(-30);
}

internal sealed class MockPlaylist(string id, string name, string owner)
{
    public readonly string Id = id;
    public string Name = name;
    public readonly string Owner = owner;
    public string Visibility = "private";
    public List<string> Collaborators = [];
    public List<JsonObject> Tracks = [];
    public string? Cover;
    public int Revision = 1;
    public readonly DateTimeOffset Created = DateTimeOffset.UtcNow.AddDays(-10);
    public DateTimeOffset Updated = DateTimeOffset.UtcNow.AddHours(-3);
}

internal sealed record InviteCode(string Code, string Owner, DateTimeOffset Expires)
{
    public readonly List<string> Joined = [];
}

internal sealed class Mock
{
    public readonly ConcurrentDictionary<string, User> Users = new(StringComparer.OrdinalIgnoreCase);
    public readonly ConcurrentDictionary<string, User> Tokens = new();
    public readonly ConcurrentDictionary<string, InviteCode> Invites = new();
    public readonly ConcurrentDictionary<string, MockPlaylist> Playlists = new();
    public readonly ConcurrentDictionary<string, ConcurrentDictionary<string, JsonObject>> History = new();
    public readonly ConcurrentDictionary<string, MockRoom> Rooms = new();
    public readonly ConcurrentDictionary<WebSocket, int> Listeners = new();
    public readonly HashSet<string> Dunav = ["key-0", "key-1", "key-2"];
    public readonly HashSet<string> Forgotten = [];
    public readonly HashSet<string> Generated = [];
    public readonly Dictionary<string, string> Edits = [];
    public readonly Dictionary<string, string> Saved = [];
    public object? BotStatus = new { presence = "Online", activity = "ListeningTo", text = "the rain", url = (string?)null };
    public bool KeyUsed;

    public string RoomList() => JsonSerializer.Serialize(Rooms.Values.Select(room => room.Public()), new JsonSerializerOptions(JsonSerializerDefaults.Web));

    public void PublishRooms()
    {
        foreach (var socket in Listeners.Keys) _ = SendText(socket, RoomList());
    }

    public static async Task SendText(WebSocket socket, string text)
    {
        try
        {
            await socket.SendAsync(Encoding.UTF8.GetBytes(text), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        catch (Exception exception) when (exception is WebSocketException or ObjectDisposedException or InvalidOperationException)
        {
        }
    }

    public static byte[] Bitmap(int size, byte red, byte green, byte blue)
    {
        var row = size * 3 + (4 - size * 3 % 4) % 4;
        var bytes = new byte[54 + row * size];
        "BM"u8.CopyTo(bytes);
        BitConverter.TryWriteBytes(bytes.AsSpan(2), bytes.Length);
        BitConverter.TryWriteBytes(bytes.AsSpan(10), 54);
        BitConverter.TryWriteBytes(bytes.AsSpan(14), 40);
        BitConverter.TryWriteBytes(bytes.AsSpan(18), size);
        BitConverter.TryWriteBytes(bytes.AsSpan(22), size);
        BitConverter.TryWriteBytes(bytes.AsSpan(26), (short)1);
        BitConverter.TryWriteBytes(bytes.AsSpan(28), (short)24);
        for (var y = 0; y < size; y++)
        for (var x = 0; x < size; x++)
        {
            var at = 54 + y * row + x * 3;
            bytes[at] = (byte)(blue * (y + 1) / size);
            bytes[at + 1] = green;
            bytes[at + 2] = (byte)(red * (x + 1) / size);
        }

        return bytes;
    }
}

/// <summary>Selo's room, per MULTIPLAYER_API.md: a clock and two barriers, no audio.</summary>
internal sealed class MockRoom(string id)
{
    private readonly ConcurrentDictionary<WebSocket, string> _users = new();
    private readonly SemaphoreSlim _gate = new(1);
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private int _loaded, _ended;
    private double _position;
    private long _since = Environment.TickCount64;

    public readonly string Id = id;
    public string Name = id;
    public string Description = "";
    public readonly List<JsonObject> Queue = [];
    public int Index;
    public bool Playing;

    public object Public() => new { roomID = Id, name = Name, description = Description };
    public IEnumerable<string> Names() => _users.Values;
    public double Position() => Playing ? _position + (Environment.TickCount64 - _since) / 1000.0 : _position;
    private static long Stamp => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    public object? Current() => Index < Queue.Count ? new { name = (string?)Queue[Index]["name"], artist = (string?)Queue[Index]["artist"] } : null;

    private async Task All(string text)
    {
        foreach (var socket in _users.Keys) await Mock.SendText(socket, text);
    }

    private string QueueJson() => "queue " + JsonSerializer.Serialize(Queue.Select(track => { var copy = track.DeepClone().AsObject(); copy.Remove("contentUrl"); return copy; }), Web);

    public async Task Join(WebSocket socket, string name)
    {
        await _gate.WaitAsync();
        try
        {
            _users[socket] = name;
            await Mock.SendText(socket, $"room name {Name}");
            await Mock.SendText(socket, $"room description {Description}");
            await Mock.SendText(socket, QueueJson());
            await Mock.SendText(socket, $"current {Index}");
            await Mock.SendText(socket, $"playing {(Playing ? "True" : "False")}");
            await Mock.SendText(socket, $"seek {Position().ToString(System.Globalization.CultureInfo.InvariantCulture)} {Stamp}");
            await All($"chat System %% User '{name}' joined the session.");
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task Leave(WebSocket socket, string name)
    {
        _users.TryRemove(socket, out _);
        await All($"chat System %% User '{name}' left the session.");
    }

    private async Task Change(int index)
    {
        Index = index;
        Playing = false;
        _position = 0;
        _loaded = 0;
        _ended = 0;
        await All("playing False");
        await All($"current {Index}");
    }

    public async Task Handle(WebSocket socket, string name, string message, Func<string, JsonObject?> find, Mock state)
    {
        await _gate.WaitAsync();
        try
        {
            var space = message.IndexOf(' ');
            var command = space < 0 ? message : message[..space];
            var argument = space < 0 ? "" : message[(space + 1)..];
            var at = int.TryParse(argument.Trim(), out var parsed) ? parsed : -1;
            switch (command)
            {
                case "add" or "addnext" when find(argument.Trim()) is { } track:
                    if (command == "add") Queue.Add(track.DeepClone().AsObject());
                    else Queue.Insert(Math.Min(Index + 1, Queue.Count), track.DeepClone().AsObject());
                    await All(QueueJson());
                    if (Queue.Count == 1) await Change(0);
                    break;
                case "remove" when at >= 0 && at < Queue.Count:
                    Queue.RemoveAt(at);
                    if (at < Index)
                    {
                        Index--;
                        await All($"index {Index}");
                    }

                    await All(QueueJson());
                    break;
                case "move":
                    var pair = argument.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (pair.Length == 2 && int.TryParse(pair[0], out var from) && int.TryParse(pair[1], out var to) && from < Queue.Count && to < Queue.Count)
                    {
                        var moved = Queue[from];
                        Queue.RemoveAt(from);
                        Queue.Insert(to, moved);
                        await All(QueueJson());
                    }

                    break;
                case "setnext" when at >= 0 && at < Queue.Count && at != Index:
                    var next = Queue[at];
                    Queue.RemoveAt(at);
                    Queue.Insert(at < Index ? Index : Math.Min(Index + 1, Queue.Count), next);
                    if (at < Index) Index--;
                    await All($"index {Index}");
                    await All(QueueJson());
                    break;
                case "skipto" when at >= 0 && at < Queue.Count:
                    await Change(at);
                    break;
                case "next" when Index + 1 < Queue.Count:
                    await Change(Index + 1);
                    break;
                case "previous" when Index > 0:
                    await Change(Index - 1);
                    break;
                case "shuffle":
                    await All($"index {Index}");
                    await All(QueueJson());
                    break;
                case "clear":
                    if (Index < Queue.Count)
                    {
                        var keep = Queue[Index];
                        Queue.Clear();
                        Queue.Add(keep);
                        Index = 0;
                    }

                    await All($"index {Index}");
                    await All(QueueJson());
                    break;
                case "playpause":
                    _position = Position();
                    _since = Environment.TickCount64;
                    Playing = !Playing;
                    await All($"seek {_position.ToString(System.Globalization.CultureInfo.InvariantCulture)} {Stamp}");
                    await All($"playing {(Playing ? "True" : "False")}");
                    break;
                case "stop":
                    Playing = false;
                    _position = 0;
                    await All("stop");
                    break;
                case "updateroom":
                    if (argument.StartsWith("name "))
                    {
                        Name = argument[5..];
                        await Mock.SendText(socket, $"room name {Name}");
                        state.PublishRooms();
                    }
                    else if (argument.StartsWith("description "))
                    {
                        Description = argument[12..];
                        await Mock.SendText(socket, $"room description {Description}");
                        state.PublishRooms();
                    }

                    break;
                case "chat":
                    await All($"chat {name} %% {argument}");
                    break;
                case "seek" when double.TryParse(argument.Trim(), System.Globalization.CultureInfo.InvariantCulture, out var seconds):
                    _position = seconds;
                    _since = Environment.TickCount64;
                    await All($"seek {seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)} {Stamp}");
                    break;
                case "loaded":
                    if (++_loaded >= _users.Count)
                    {
                        _loaded = 0;
                        _position = 0;
                        _since = Environment.TickCount64;
                        Playing = true;
                        await All($"seek 0 {Stamp}");
                        await All("playing True");
                    }

                    break;
                case "end":
                    if (++_ended >= _users.Count)
                    {
                        _ended = 0;
                        if (Index + 1 < Queue.Count) await Change(Index + 1);
                        else Playing = false;
                    }

                    break;
                case "sync":
                    await Mock.SendText(socket, $"sync {Position().ToString(System.Globalization.CultureInfo.InvariantCulture)} {Stamp}");
                    break;
            }
        }
        finally
        {
            _gate.Release();
        }
    }
}
