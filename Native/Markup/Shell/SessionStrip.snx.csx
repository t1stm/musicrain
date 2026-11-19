// components/session/SessionStrip.svelte: the room's name, its sync and a way out.
var renaming = State(false);
var draft = State("");
var title = Computed(() => RoomSession.Name is { Length: > 0 } name ? name : "Untitled room");
var hold = Computed(() => RoomSession.Status.Value == "holding" ? "holding" : RoomSession.Status.Value == "synced" ? "playing" : "idle");
Router.CloseOnBack(() => renaming.Value, () => renaming.Value = false);

static string Signed(int value, string unit) => $"{(value > 0 ? "+" : value < 0 ? "−" : "")}{Math.Abs(value)} {unit}";

var stats = Computed(() => string.Join(" · ",
    Signed(RoomSession.OffsetMs.Value, "ms"), $"{RoomSession.PingMs.Value} ms rtt", $"{AudioState.Rate.Value:F4}×",
    RoomSession.DriftPpm.Value is { } ppm ? Signed(ppm, "ppm") : "? ppm"));

var legend = Computed(() =>
{
    var offset = RoomSession.OffsetMs.Value;
    var standing = offset == 0 ? "level with the room" : $"{Math.Abs(offset)} ms {(offset > 0 ? "behind" : "ahead of")} the room";
    var drift = RoomSession.DriftPpm.Value is { } ppm ? $"clock runs {Math.Abs(ppm)} ppm {(ppm > 0 ? "fast" : "slow")}" : "clock drift still measuring";
    return $"{standing} · {RoomSession.PingMs.Value} ms round trip · playing at {AudioState.Rate.Value:F4}× · {drift}";
});

void StartRename()
{
    draft.Value = RoomSession.Name;
    renaming.Value = true;
}

void Commit()
{
    if (!renaming.Peek) return;
    RoomSession.Rename(draft.Peek);
    renaming.Value = false;
}

void Leave()
{
    RoomSession.Disconnect();
    Router.Goto("/rooms");
}
