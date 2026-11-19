var serviceName = name;
var accounts = Computed(() => snapshot.Items("accounts"));
var players = Computed(() => snapshot.Items("players"));
var events = Computed(() => Enumerable.Reverse(snapshot.Items("events")).Select((entry, index) => (Event: entry, Key: index)).ToList());
var numberedPlayers = Computed(() => players.Value.Select((player, index) => (Player: player, Key: index)).ToList());
var numberedAccounts = Computed(() => accounts.Value.Select((account, index) => (Account: account, First: index == 0)).ToList());
var cards = Computed(() => new List<AdminModel.Card>
{
    new(accounts.Value.Count.ToString(), "accounts"), new(players.Value.Count.ToString(), "playing"),
    new(players.Value.Sum(player => (long)player.Number("listeners")).ToString(), "listeners"), new(snapshot.Text("api") ?? "—", "reading from")
});

static string StatusText(JsonView? status) => status == null ? "—"
    : status.Text("activity") != null ? $"{status.Text("presence")}, {status.Text("activity")} {status.Text("text") ?? ""}"
    : status.Text("presence") ?? "—";

static string Position(JsonView player)
{
    var length = player.Text("length");
    return player.Flag("paused") ? $"{player.Text("elapsed")} paused" : $"{player.Text("elapsed")}{(length != null ? $" / {length}" : "")}";
}

static string Playing(JsonView player)
{
    var track = player.Text("track");
    var requester = player.Text("requester");
    return track != null ? track + (requester != null ? $" ({requester})" : "") : "—";
}
