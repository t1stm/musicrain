// The chat and queue buttons: a badge with the unread count, or with the queue's length.
var player = Context.Player;
var count = Computed(() => tab == "chat" ? RoomSession.Unread.Value : Queue.Items.Value.Count);
var on = Computed(() => player.Dock.Value == tab);
