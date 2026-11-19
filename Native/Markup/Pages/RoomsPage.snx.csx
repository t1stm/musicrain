App.SetTitle("Rooms · musicrain");
var filter = State("");
var newName = State("");
var starting = State(false);
var startError = State("");

Rooms.Connect();
Scope!.OnDispose(Rooms.Disconnect);

var term = Computed(() => filter.Value.Trim().ToLowerInvariant());
var matched = Computed(() => term.Value != ""
    ? Rooms.List.Value.Where(room => Songs.RoomLabel(room).Contains(term.Value, StringComparison.OrdinalIgnoreCase) ||
                                  room.Description.Contains(term.Value, StringComparison.OrdinalIgnoreCase)).ToList()
    : Rooms.List.Value);
var named = Computed(() => matched.Value.Where(room => !Songs.IsUnnamed(room)).Select((room, index) => (Room: room, First: index == 0)).ToList());
var unnamed = Computed(() => matched.Value.Where(Songs.IsUnnamed).Select((room, index) => (Room: room, First: index == 0)).ToList());

void Start() => Async.Run(async () =>
{
    starting.Value = true;
    startError.Value = "";
    try
    {
        var room = await Songs.CreateRoom();
        if (newName.Peek.Trim() != "") RoomSession.Prime([$"updateroom name {newName.Peek.Trim()}"]);
        Router.Goto($"/room?id={room.RoomID}");
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        startError.Value = exception is AudioApiError ? exception.Message : "Could not start a room.";
        starting.Value = false;
    }
});
