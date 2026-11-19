// Focus is sharpness on the web; here it can only be brightness, with no per-text blur.
FlexPanel list = null!;
var rows = new Dictionary<int, UIElement>();
var active = LyricsState.ActiveIndex;

// Half the pane above the first line and half below the last, so the sung line sits on the
// pane's middle: padding-block: 50cqh has no unit here, so it follows the pane by hand.
var half = State(0f);
OnMount(() => list.AfterLayout = () =>
{
    var halfHeight = Math.Max(0, list.Computed.Height / 2);
    if (Math.Abs(half.Peek - halfHeight) >= 1) half.Value = halfHeight;
});

// The ticker: the playhead against the timestamps, written only when the line changes.
Frame.Tick(() =>
{
    if (AudioState.Paused.Peek) return true;
    var index = Lib.ActiveIndexAt(words.Lines, AudioState.PositionNow());
    if (index != active.Peek) active.Value = index;
    return true;
});

Effect(() =>
{
    var at = active.Value;
    Untrack(() =>
    {
        if (rows.TryGetValue(at, out var row) && !row.IsDisposed) list.CenterOn(row);
    });
});

void SeekTo(LyricLine line)
{
    if (line.At is { } at) PlayerState.Seek(at);
}
