App.SetTitle("Playlists · musicrain");
var sharedLoading = State(true);
var mineLoading = State(false);
Async.Run(async () =>
{
    try
    {
        await PlaylistStore.LoadPublic();
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        App.Log.Debug("[Playlists] {Message}", exception.Message);
    }

    sharedLoading.Value = false;
});

Effect(() =>
{
    var token = Account.Token.Value;
    Untrack(() =>
    {
        Async.Run(PlaylistStore.LoadFriends);
        if (token == null)
        {
            Async.Run(PlaylistStore.LoadMine);
            return;
        }

        mineLoading.Value = true;
        Async.Run(async () =>
        {
            await PlaylistStore.LoadMine();
            mineLoading.Value = false;
        });
    });
});

var mine = Computed(() => PlaylistStore.Mine.Value.Where(playlist => playlist.Owner == Account.Username.Value).ToList());
var sharedWithYou = Computed(() => PlaylistStore.Mine.Value.Where(playlist => playlist.Owner != Account.Username.Value).ToList());
var groups = Computed(() => new[] { ("Public", "public"), ("Friends", "friends"), ("Private", "private") }
    .Select(section => (Label: section.Item1, List: mine.Value.Where(playlist => playlist.Visibility == section.Item2).ToList()))
    .Where(section => section.List.Count > 0).ToList());
