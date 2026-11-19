// routes/(app)/settings: the list, and whichever category is open. The list is the index on a
// phone; wider, a rail with nothing beside it is half a page of nothing, so the index opens the
// first category in place.
var wide = Context.Viewport.Small;
var path = Computed(() => Router.Path);
var index = Computed(() => path.Value == "/settings");
Effect(() =>
{
    if (wide.Value && index.Value) Frame.Post(() => Router.Goto("/settings/account", true));
});
Effect(() =>
{
    if (Account.Token.Value != null && !Friends.Loaded) Async.Run(Friends.Load);
});

(string Href, string Label, Func<string> Summary)[] categories =
[
    ("/settings/account", "Account", () => Account.Username.Value ?? "Signed out"),
    ("/settings/friends", "Friends", () => !Account.SignedIn ? "Signed out" : Friends.Loaded ? $"{Friends.List.Value.Count} {(Friends.List.Value.Count == 1 ? "friend" : "friends")}" : ""),
    ("/settings/playback", "Playback", () => Quality.Codec.Value == "FLAC" ? "FLAC" : $"{Quality.Codec.Value} · {Quality.Bitrate.Value}"),
    ("/settings/rooms", "Rooms", () => User.Username.Value is { Length: > 0 } name ? name : "Anonymous"),
    ("/settings/advanced", "Advanced", () => "")
];

void Up()
{
    if (Router.Previous == "/settings") Router.Back();
    else Router.Goto("/settings");
}
