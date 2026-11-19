// routes/(app)/+layout.svelte: the header, the strip, the page, the dock and the player.
var player = Context.Player;
var viewport = Context.Viewport;
var docked = Computed(() => player.Dock.Value != null && viewport.Large.Value);

Effect(() =>
{
    RoomSession.ChatOpen.Value = player.Dock.Value == "chat";
    if (player.Dock.Value == "chat") RoomSession.Unread.Value = 0;
});

// A rename confirms to the sender only, so the room's title reaches everybody else through
// the lobby feed: open for as long as the session is.
Effect(() =>
{
    if (!RoomSession.InRoom) return;
    Rooms.Connect();
    OnCleanup(Rooms.Disconnect);
});
