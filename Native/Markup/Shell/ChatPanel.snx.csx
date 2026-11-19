// components/chat/Chat.svelte.
var draft = State("");
FlexPanel log = null!;

void Send()
{
    var text = draft.Peek.Trim();
    if (text == "") return;
    RoomSession.Send($"chat {text}");
    draft.Value = "";
}

// New lines scroll the log to its end, once they are laid out.
OnMount(() => Effect(() =>
{
    _ = RoomSession.Chat.Value.Count;
    Frame.After(1, () =>
    {
        if (log is { IsDisposed: false }) log.ScrollY = 1e9f;
    });
}));
