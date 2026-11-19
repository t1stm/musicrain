App.SetTitle("Rooms · Settings · musicrain");
var draft = State(User.Username.Peek ?? "");
var saved = State(false);
Effect(() => draft.Value = User.Username.Value ?? "");
// Typing un-says "saved".
Effect(() =>
{
    _ = draft.Value;
    Untrack(() => saved.Value = false);
});

void Save()
{
    User.Choose(draft.Peek);
    saved.Value = true;
}

var latency = State(AudioState.LatencyMsSignal.Peek.ToString());
Effect(() => latency.Value = AudioState.LatencyMsSignal.Value.ToString());

void CommitLatency()
{
    if (int.TryParse(latency.Peek, out var parsed)) AudioState.LatencyMs = parsed;
    else latency.Value = AudioState.LatencyMsSignal.Peek.ToString();
}
