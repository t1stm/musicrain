// components/player/layers/lyrics: the pane owns the fetch, so it loads when the listener opens
// it and again when the track changes.
Effect(() =>
{
    _ = Current.Id.Value;
    Untrack(LyricsState.Load);
});
var status = LyricsState.Status;
var words = LyricsState.Words;
