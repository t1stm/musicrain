App.SetTitle("Friends · Settings · musicrain");
var asking = State<string?>(null);
var inviting = State(false);
var typed = State("");
var confirming = State<string?>(null);
var landed = State(new List<string>());
var note = State("");
var now = State(DateTime.UtcNow);

// A friend link opens here with ?code=: take it out of the URL and ask.
Effect(() =>
{
    var arrived = Router.Query("code");
    if (arrived == "") return;
    Untrack(() =>
    {
        Router.Goto("/settings/friends", true);
        asking.Value = arrived;
    });
});

Router.CloseOnBack(() => confirming.Value != null, () => confirming.Value = null);

Effect(() =>
{
    if (Account.Token.Value == null) return;
    Async.Run(Friends.Load);
    Async.Run(Friends.PollInvite);
    Async.Run(PlaylistStore.LoadMine);
});

HashSet<string>? seen = null;
Effect(() =>
{
    var list = Friends.List.Value;
    if (!Friends.Loaded) return;
    Untrack(() =>
    {
        if (seen != null)
        {
            var fresh = list.Where(name => !seen.Contains(name)).ToList();
            if (fresh.Count > 0) landed.Value = [.. landed.Peek, .. fresh];
        }

        seen = list.ToHashSet();
    });
});

var live = Computed(() => Friends.CurrentInvite.Value != null && !Friends.Ended.Value);
var left = Computed(() =>
{
    _ = now.Value;
    return Friends.CurrentInvite.Value is { } invite ? Friends.SecondsLeft(invite.ExpiresUtc) : 0;
});
Frame.Every(1000, () => now.Value = DateTime.UtcNow);

static bool Same(string first, string? second) => second != null && string.Equals(first, second, StringComparison.OrdinalIgnoreCase);

string Ties(string name)
{
    var mine = PlaylistStore.Mine.Value;
    var theirs = mine.Where(playlist => Same(playlist.Owner, name)).Select(playlist => playlist.Name).ToList();
    var yours = mine.Where(playlist => playlist.Owner == Account.Username.Value && playlist.Collaborators.Any(collaborator => Same(collaborator, name))).Select(playlist => playlist.Name).ToList();
    static string Named(List<string> list) => list.Count == 1 ? list[0] : $"{list.Count} playlists";
    return string.Join(" · ", new[]
    {
        yours.Count > 0 ? $"Edits {Named(yours)}" : "",
        theirs.Count > 0 ? $"{(yours.Count > 0 ? "you" : "You")} edit {Named(theirs)}" : ""
    }.Where(part => part != ""));
}

void ShowCode() => Async.Run(async () =>
{
    if (await Friends.OpenInvite() != null) inviting.Value = true;
});

void Accepted(AcceptAnswer answer)
{
    note.Value = answer.AlreadyFriends ? $"You and {answer.Username} are already friends." : $"You and {answer.Username} are friends now.";
    asking.Value = null;
}

void AddTyped() => Async.Run(async () =>
{
    if (typed.Peek.Trim() == "") return;
    var answer = await Friends.Accept(typed.Peek);
    if (answer == null) return;
    typed.Value = "";
    Accepted(answer);
});

void Remove(string name) => Async.Run(async () =>
{
    confirming.Value = null;
    await Friends.Remove(name);
    await PlaylistStore.LoadMine();
});

string Sub(string name) => landed.Value.Contains(name) ? "Added just now" : Ties(name);
