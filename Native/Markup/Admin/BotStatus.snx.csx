// One account's Discord status: presence, activity, what it says, and a stream's link.
var serviceName = name;
var botAccount = account;
var key = botAccount.Text("name") ?? "";
var status = botAccount.Child("status");
var presence = State(status?.Text("presence") ?? "Online");
var activity = State(status?.Text("activity") ?? "none");
var text = State(status?.Text("text") ?? "");
var url = State(status?.Text("url") ?? "");
var busy = State(false);
var error = State("");
var allowed = Computed(() => Fleet.May(serviceName));
var reason = Computed(() => allowed.Value ? "" : Fleet.Needs(serviceName));
IReadOnlyList<(string Value, string Label)> presences = new[] { "Online", "Idle", "DoNotDisturb", "Invisible" }.Select(option => (option, option)).ToList();
IReadOnlyList<(string Value, string Label)> activities = new[] { "none", "Playing", "ListeningTo", "Watching", "Competing", "Streaming" }.Select(option => (option, option)).ToList();

void Save(bool clear) => Async.Run(async () =>
{
    var parameters = new List<KeyValuePair<string, string>> { AdminModel.Pair("account", key) };
    if (!clear)
    {
        parameters.Add(AdminModel.Pair("presence", presence.Peek));
        parameters.Add(AdminModel.Pair("activity", activity.Peek));
        if (activity.Peek != "none") parameters.Add(AdminModel.Pair("text", text.Peek));
        if (activity.Peek == "Streaming") parameters.Add(AdminModel.Pair("url", url.Peek));
    }

    busy.Value = true;
    error.Value = "";
    try
    {
        await Fleet.Act<System.Text.Json.JsonElement>(serviceName, clear ? "clear-status" : "set-status", parameters);
        if (clear)
        {
            presence.Value = "Online";
            activity.Value = "none";
            text.Value = "";
            url.Value = "";
        }
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException or System.Text.Json.JsonException)
    {
        error.Value = exception.Message;
    }
    finally
    {
        busy.Value = false;
    }
});
