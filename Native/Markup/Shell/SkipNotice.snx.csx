// components/player/SkipNotice.svelte.
var count = Computed(() => Skipped.Tracks.Value.Count);
var mode = Computed(() => RoomSession.InRoom ? "room" : Skipped.Stopped.Value ? "stopped" : "alone");
var rows = Computed(() => Skipped.Tracks.Value.Select((skip, index) => (Skip: skip, First: index == 0)).ToList());

bool Dry(int index)
{
    var count = Skipped.Tracks.Peek.Count;
    for (var letter = 0; letter < Math.Min(count, 26); letter++)
        if ((letter * 7 + 3) % 26 == index)
            return true;
    return false;
}

string Title() => mode.Value switch
{
    "stopped" => "Stopped after three tracks didn't load",
    "room" => $"{(count.Value == 1 ? "A track" : $"{count.Value} tracks")} didn't load for you",
    _ => $"Skipped {(count.Value == 1 ? "a track" : $"{count.Value} tracks")} that didn't load"
};

string Body() => mode.Value switch
{
    "stopped" => "Three in a row points to the server, not the tracks, so playback is paused.",
    "room" => "The room played on without you. You'll hear the next track as usual.",
    _ => "Playback moved on. Skipped tracks stay in your queue, so you can try them again."
};

void Done()
{
    if (mode.Peek == "stopped") AudioState.Paused.Value = false;
    Skipped.Dismiss();
}
