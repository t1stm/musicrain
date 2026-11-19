using Musicrain.Core;
using Musicrain.Logic;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Stores;

/// <summary>state/account.svelte.ts.</summary>
public static class Account
{
    private const string StorageKey = "musicrain.token";

    public static readonly State<string?> Username = State<string?>(null);
    public static readonly State<string?> Token = State<string?>(null);
    public static readonly State<bool> Busy = State(false);
    public static readonly State<string> Error = State("");
    public static readonly State<string?> Role = State<string?>(null);
    public static readonly State<List<string>> Permissions = State(new List<string>());
    public static readonly State<bool> Checked = State(false);

    public static bool SignedIn => Token.Value != null;
    public static bool IsStaff => Role.Value is "owner" or "admin";
    public static bool IsOwner => Role.Value == "owner";
    public static bool Can(string permission) => Permissions.Value.Contains(permission);

    public static void Load()
    {
        var session = Storage.GetJson<Session>(StorageKey);
        if (session == null) return;
        if (!DateTimeOffset.TryParse(session.ExpiresUtc, out var expires) || expires <= DateTimeOffset.UtcNow)
        {
            Forget();
            return;
        }

        Username.Value = session.Username;
        Token.Value = session.Token;
        Async.Run(() => Renew(session.Token));
    }

    private static async Task Renew(string token)
    {
        try
        {
            var answer = await Accounts.GetMe(token);
            if (Token.Peek != token) return;
            Role.Value = answer.Role;
            Permissions.Value = answer.Permissions ?? [];
            Checked.Value = true;
            var stored = Storage.GetJson<Session>(StorageKey);
            if (stored?.Token == token) Storage.SetJson(StorageKey, stored with { ExpiresUtc = answer.ExpiresUtc });
        }
        catch (AudioApiError error)
        {
            Reject(error.Status);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            // Being offline is not being signed out.
        }
    }

    public static Task Refresh() => Token.Peek is { } token ? Renew(token) : Task.CompletedTask;

    public static Task<bool> SignUp(string username, string password) => Attempt(() => Accounts.Register(username, password));
    public static Task<bool> SignIn(string username, string password) => Attempt(() => Accounts.Login(username, password));

    public static void Reject(int status)
    {
        if (status == 401 && Token.Peek != null) Forget();
    }

    public static Task<(int Value, string? Error)> SignOutEverywhere() => Change(Accounts.SignOutEverywhere);

    public static Task<(bool Value, string? Error)> ChangePassword(string current, string password) =>
        Change(async token =>
        {
            Keep(await Accounts.ChangePassword(token, current, password));
            return true;
        });

    public static Task<(bool Value, string? Error)> Rename(string username, string password) =>
        Change(async token =>
        {
            var renamed = await Accounts.Rename(token, username, password);
            Username.Value = renamed;
            if (Storage.GetJson<Session>(StorageKey) is { } stored) Storage.SetJson(StorageKey, stored with { Username = renamed });
            return true;
        });

    public static Task<(bool Value, string? Error)> DeleteAccount(string password) =>
        Change(async token =>
        {
            await Accounts.Delete(token, password);
            Forget();
            return true;
        });

    private static async Task<(T Value, string? Error)> Change<T>(Func<string, Task<T>> request)
    {
        if (Token.Peek is not { } token) return (default!, "Sign in first.");
        Busy.Value = true;
        try
        {
            return (await request(token), null);
        }
        catch (AudioApiError error)
        {
            Reject(error.Status);
            return (default!, error.Message);
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            return (default!, "Could not reach the audio service.");
        }
        finally
        {
            Busy.Value = false;
        }
    }

    public static async Task SignOut()
    {
        var token = Token.Peek;
        Forget();
        if (token == null) return;
        try
        {
            await Accounts.Logout(token);
        }
        catch
        {
            // Best effort: the token is dropped here whether or not Dom heard about it.
        }
    }

    private static async Task<bool> Attempt(Func<Task<Session>> request)
    {
        Busy.Value = true;
        Error.Value = "";
        try
        {
            Keep(await request());
            return true;
        }
        catch (AudioApiError error)
        {
            Error.Value = error.Message;
            return false;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            Error.Value = "Could not reach the audio service.";
            return false;
        }
        finally
        {
            Busy.Value = false;
        }
    }

    private static void Keep(Session session)
    {
        Username.Value = session.Username;
        Token.Value = session.Token;
        Storage.SetJson(StorageKey, session);
        Async.Run(() => Renew(session.Token));
    }

    private static void Forget()
    {
        Username.Value = null;
        Token.Value = null;
        Role.Value = null;
        Permissions.Value = [];
        Checked.Value = false;
        Storage.Remove(StorageKey);
    }
}

/// <summary>state/playlists.svelte.ts.</summary>
public static class PlaylistStore
{
    public static readonly State<List<PlaylistSummary>> Mine = State(new List<PlaylistSummary>());
    public static readonly State<List<PlaylistSummary>> Shared = State(new List<PlaylistSummary>());
    public static readonly State<List<PlaylistSummary>> Friends = State(new List<PlaylistSummary>());
    public static readonly State<bool> Loading = State(false);
    public static readonly State<string> Error = State("");

    public static List<PlaylistSummary> Others
    {
        get
        {
            var editable = Mine.Value.Select(playlist => playlist.Id).ToHashSet();
            return Shared.Value.Where(playlist => playlist.Owner != Account.Username.Value && !editable.Contains(playlist.Id)).ToList();
        }
    }

    public static async Task LoadMine()
    {
        if (Account.Token.Peek == null)
        {
            Mine.Value = [];
            return;
        }

        await Attempt(async token => Mine.Value = await Playlists.Mine(token));
    }

    public static async Task LoadFriends()
    {
        if (Account.Token.Peek == null)
        {
            Friends.Value = [];
            return;
        }

        await Attempt(async token => Friends.Value = await Playlists.Friends(token));
    }

    public static async Task LoadPublic() => Shared.Value = await Playlists.Public();

    public static async Task<Playlist?> Save(PlaylistEdit edit)
    {
        Playlist? made = null;
        await Attempt(async token =>
        {
            made = await Playlists.Create(token, edit);
            Mine.Value = [made, .. Mine.Peek];
            Reflect(made);
        });
        return made;
    }

    /// <summary>Null when it failed; Stale when somebody else changed the tracks first.</summary>
    public static async Task<(Playlist? Saved, bool Stale)> Update(string id, PlaylistEdit edit)
    {
        Playlist? changed = null;
        var stale = false;
        await Attempt(async token =>
        {
            try
            {
                var saved = await Playlists.Patch(token, id, edit);
                changed = saved;
                Mine.Value = Mine.Peek.Select(playlist => playlist.Id == id ? saved : playlist).ToList();
                Reflect(saved);
            }
            catch (AudioApiError error) when (error.Status == 409)
            {
                stale = true;
            }
        });
        return (changed, stale);
    }

    public static async Task<bool?> Add(string id, SearchResult track)
    {
        bool? added = null;
        await Attempt(async token =>
        {
            var answer = await Playlists.Append(token, id, Lib.ToSnapshot(track));
            Mine.Value = Mine.Peek.Select(playlist => playlist.Id == id ? answer.Playlist : playlist).ToList();
            Reflect(answer.Playlist);
            added = answer.Added;
        });
        return added;
    }

    public static async Task<string?> SetCover(string id, string path)
    {
        string? url = null;
        await Attempt(async token =>
        {
            url = await Playlists.UploadCover(token, id, path);
            await LoadMine();
        });
        return url;
    }

    public static async Task Remove(string id)
    {
        await Attempt(async token =>
        {
            await Playlists.Delete(token, id);
            Mine.Value = Mine.Peek.Where(playlist => playlist.Id != id).ToList();
            Shared.Value = Shared.Peek.Where(playlist => playlist.Id != id).ToList();
        });
    }

    private static void Reflect(PlaylistSummary playlist)
    {
        var without = Shared.Peek.Where(shared => shared.Id != playlist.Id).ToList();
        Shared.Value = playlist.Visibility == "public" ? [playlist, .. without] : without;
    }

    private static async Task Attempt(Func<string, Task> work)
    {
        if (Account.Token.Peek is not { } token) return;
        Loading.Value = true;
        Error.Value = "";
        try
        {
            await work(token);
        }
        catch (AudioApiError error)
        {
            Error.Value = error.Message;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            Error.Value = "Could not reach the audio service.";
        }
        finally
        {
            Loading.Value = false;
        }
    }
}

/// <summary>state/friends.svelte.ts.</summary>
public static class Friends
{
    public static readonly State<List<string>> List = State(new List<string>());
    private static readonly State<string?> LoadedFor = State<string?>(null);
    public static readonly State<Invite?> CurrentInvite = State<Invite?>(null);
    public static readonly State<bool> Ended = State(false);
    public static readonly State<string> Error = State("");

    public static bool Loaded => Account.Token.Value != null && LoadedFor.Value == Account.Token.Value;

    public static string Spaced(string code) => code.Length > 4 ? $"{code[..4]}-{code[4..]}" : code;
    public static string InviteLink(string code) => $"{App.SiteUrl}/settings/friends?code={code}";

    public static double SecondsLeft(string expiresUtc) =>
        DateTimeOffset.TryParse(expiresUtc, out var at) ? Math.Max(0, (at - DateTimeOffset.UtcNow).TotalSeconds) : 0;

    public static string MinutesAndSeconds(double seconds) => $"{(int)(seconds / 60)}:{(int)(seconds % 60):00}";

    public static async Task Load()
    {
        if (Account.Token.Peek == null)
        {
            List.Value = [];
            return;
        }

        await Attempt(async token =>
        {
            List.Value = await Accounts.Friends(token);
            LoadedFor.Value = token;
        });
    }

    public static async Task<Invite?> OpenInvite()
    {
        await Attempt(async token =>
        {
            CurrentInvite.Value = await Accounts.OpenInvite(token);
            Ended.Value = false;
        });
        return CurrentInvite.Peek;
    }

    public static async Task PollInvite()
    {
        if (Account.Token.Peek is not { } token) return;
        try
        {
            var next = await Accounts.CurrentInvite(token);
            var grew = next.Joined.Count > (CurrentInvite.Peek?.Joined.Count ?? 0);
            CurrentInvite.Value = next;
            Ended.Value = false;
            if (grew) await Load();
        }
        catch (AudioApiError error)
        {
            Account.Reject(error.Status);
            if (error.Status == 404) Ended.Value = true;
        }
        catch (HttpRequestException)
        {
            // Next poll.
        }
    }

    public static async Task EndInvite()
    {
        await Attempt(Accounts.EndInvite);
        Ended.Value = true;
    }

    public static async Task<AcceptAnswer?> Accept(string code)
    {
        AcceptAnswer? answer = null;
        await Attempt(async token =>
        {
            answer = await Accounts.AcceptInvite(token, code);
            await Load();
        });
        return answer;
    }

    public static async Task Remove(string username)
    {
        await Attempt(async token =>
        {
            await Accounts.Unfriend(token, username);
            List.Value = List.Peek.Where(name => name != username).ToList();
        });
    }

    private static async Task Attempt(Func<string, Task> work)
    {
        if (Account.Token.Peek is not { } token) return;
        Error.Value = "";
        try
        {
            await work(token);
        }
        catch (AudioApiError error)
        {
            Account.Reject(error.Status);
            Error.Value = error.Message;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException)
        {
            Error.Value = "Could not reach the audio service.";
        }
    }
}
