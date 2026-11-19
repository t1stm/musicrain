// The lifted row and its moves. Sundex can't copy a subtree's paint, so the preview is a
// small card of the same track, and the row it came from is faded out while the menu is open.
var menu = Context.Menu;
var request = menu.Open.Peek!;
var track = request.Track;
var folder = request.Folder;
var view = State("actions");
var shown = State(0f);
var lift = State(0f);
var closing = false;
FlexPanel column = null!;
FlexPanel lifted = null!;
// A song row is lifted as a copy of itself, as wide as it was up to max-w-lg; anything else
// (a card, a folder) as the small card.
var rowWidth = request.Anchor is { } anchorElement && anchorElement.Classes.Contains("song-row") ? anchorElement.Computed.Width : 0f;
global::Sundex.Components.Abstractions.Values.LiteralOrComputable copyWidth = Math.Min(rowWidth + 14, 512);

void Close()
{
    if (closing) return;
    closing = true;
    var from = shown.Peek;
    Ease.To(120, progress => shown.Value = from * (float)(1 - progress), menu.Close);
}

Router.CloseOnBack(() => !closing, Close);
Ease.To(220, progress => shown.Value = (float)progress);

// From where the row was to the middle: a translation only, since a subtree has no transform.
OnMount(() =>
{
    if (request.Anchor is not { } anchor) return;
    var fromY = anchor.Computed.AbsoluteY;
    Frame.After(1, () =>
    {
        var to = lifted.Computed.AbsoluteY;
        Ease.To(380, progress => lift.Value = (float)(1 - progress) * (fromY - to));
    });
});

if (Account.Token.Peek != null && PlaylistStore.Mine.Peek.Count == 0) Async.Run(PlaylistStore.LoadMine);

// ── Actions ──
var copied = State(false);
void Then(Action move)
{
    move();
    Close();
}

void PlayNext() => Then(() => (request.Next ?? (() => Queue.PlayNext(track!)))());
void AddLast() => Then(() => (request.Last ?? (() => Queue.Add(track!)))());
void GoArtist() => Then(() => Router.Goto($"/artist?term={Url.Escape(Lib.HeroArtist(track!.Artist))}"));

void CopyId()
{
    App.Game.ClipboardString = track!.Id;
    copied.Value = true;
    Frame.After(900, Close);
}

void DownloadRaw()
{
    // A browser saves the file; here it goes to the user's Downloads folder.
    var item = track!;
    Async.Run(async () =>
    {
        var name = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads", $"{item.Artist} - {item.Name}");
        await System.IO.File.WriteAllBytesAsync(name, await Api.Http.GetByteArrayAsync(item.ContentUrl));
        App.Log.Information("[Menu] Saved {Name}", name);
    });
    Close();
}

void OpenInStudio()
{
    var item = track!;
    Close();
    Router.Goto("/studio");
    if (Current.Id.Peek == item.Id) return;
    var queued = Queue.Find(item);
    if (queued == -1) Queue.PlayNow(item);
    else Queue.PlayIndex(queued);
}

void ShowPicker()
{
    Async.Run(PlaylistStore.LoadMine);
    view.Value = "pick";
}

// ── Folder ──
var starting = State(false);
var playFailed = State(false);
void PlayAll() => Async.Run(async () =>
{
    starting.Value = true;
    playFailed.Value = false;
    try
    {
        var tracks = await Songs.BrowseTracks(folder!.Path);
        Queue.ReplaceWith(tracks.Select(entry => entry with { Origin = new Origin("browse", folder.Path) }));
        Close();
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        playFailed.Value = true;
    }
    finally
    {
        starting.Value = false;
    }
});
