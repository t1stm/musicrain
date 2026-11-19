var serviceName = name;
var cards = Computed(() => new List<AdminModel.Card> { new(snapshot.Count("count"), "rooms"), new(snapshot.Items("rooms").Sum(room => room.Items("users").Count).ToString(), "listeners") });
var rooms = Computed(() => snapshot.Items("rooms"));

static string Playing(JsonView room) => room.Child("player")?.Child("current") is { } current ? $"{current.Text("name") ?? "?"} — {current.Text("artist") ?? "?"}" : "—";
static string Queued(JsonView room) => room.Child("player") is { } player && player.Number("queueLength") > 0 ? $"{player.Number("currentIndex") + 1}/{player.Number("queueLength")}" : "empty";
static string Position(JsonView room) => room.Child("player")?.Flag("playing") == true ? $"{Math.Round(room.Child("player")!.Number("positionSeconds"))}s" : "paused";
