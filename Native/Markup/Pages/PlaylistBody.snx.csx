var playlistPage = model;

FlexPanel page = null!;
void NearEnd()
{
    if (page.MaxScrollY - page.ScrollY > 1200 || playlistPage.Shown.Peek >= playlistPage.Tracks.Peek.Count) return;
    Frame.Post(() => playlistPage.Shown.Value += Lib.Step);
}

void Menu(PlaylistModel.Row row, UIElement anchor) =>
    Context.Menu.Track(playlistPage.Queued(row.Track), anchor, replace: playlistPage.CanEdit.Peek ? result => playlistPage.ReplaceAt(row.Index, result) : null);
