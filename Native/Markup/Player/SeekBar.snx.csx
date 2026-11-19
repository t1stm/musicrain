var player = Context.Player;
var length = Computed(() => Current.LengthSeconds.Value);
var played = Computed(() => length.Value > 0 ? Math.Clamp(AudioState.CurrentSeconds.Value / length.Value, 0, 1) : 0);
var buffered = Computed(() => length.Value > 0 ? (float)Math.Clamp(AudioState.BufferedSeconds.Value / length.Value, 0, 1) : 0f);

// Dragging fires on every move; in a room that would be sixty seeks a second for everybody.
IDisposable? pending = null;
void Seek(double fraction)
{
    var seconds = fraction * Current.LengthSeconds.Peek;
    if (RoomSession.RoomId.Peek == null)
    {
        PlayerState.Seek(seconds);
        return;
    }

    pending?.Dispose();
    pending = Frame.After(150, () =>
    {
        pending = null;
        PlayerState.Seek(seconds);
    });
}
