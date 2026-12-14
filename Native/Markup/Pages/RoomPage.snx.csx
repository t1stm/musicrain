App.SetTitle("this room · musicrain");
var roomId = Computed(() => Router.Query("id"));
var draftName = State("");
var heading = Computed(() => RoomSession.Name is { Length: > 0 } name ? name : "this room");
var upNext = Computed(() => Queue.Items.Value.Skip(Queue.CurrentIndex.Value + 1).Select((item, offset) => (Item: item, Offset: offset, Key: item.Id + offset)).ToList());

// Native has no autoplay policy: `blocked` only holds when no output would open and the player
// fell back to a silent device. The press that clears it does not open one again.
var held = Computed(() => AudioState.Blocked.Value == true && roomId.Value != "" && User.Username.Value != null);
var releasing = State(false);

Rooms.Connect();
Scope!.OnDispose(Rooms.Disconnect);

Effect(() =>
{
    var id = roomId.Value;
    if (id == "" || User.Username.Value == null || AudioState.Blocked.Value != false) return;
    if (RoomSession.Gone.Value == id) return;
    if (RoomSession.RoomId.Value == id && RoomSession.JoinedAs.Value == User.Username.Value) return;
    var name = User.Username.Value;
    Untrack(() => RoomSession.Connect(id, name));
});

void Release()
{
    releasing.Value = true;
    AudioState.Unblock();
}
