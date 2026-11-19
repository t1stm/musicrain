// home/song/Song.svelte.
var item = origin != null ? song with { Origin = origin } : song;
var added = State(false);
IDisposable? settle = null;
FlexPanel card = null!;

void Add()
{
    Queue.Add(item);
    added.Value = true;
    settle?.Dispose();
    settle = Frame.After(1100, () => added.Value = false);
}
