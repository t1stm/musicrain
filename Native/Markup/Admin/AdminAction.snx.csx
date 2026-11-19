// Action.svelte. Without the permission it stays on screen, disabled, saying what to ask for.
var asking = State(false);
var busy = State(false);
var error = State("");
var allowed = Computed(() => Fleet.May(target));

void Run(string? value) => Async.Run(async () =>
{
    var sent = parameters?.ToList() ?? [];
    if (ask != null && value != null)
    {
        sent.RemoveAll(pair => pair.Key == ask.Name);
        sent.Add(new KeyValuePair<string, string>(ask.Name, value));
    }

    busy.Value = true;
    try
    {
        await Fleet.Act<System.Text.Json.JsonElement>(target, action, sent);
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException or System.Text.Json.JsonException)
    {
        error.Value = exception is AudioApiError ? exception.Message : "The action failed.";
    }
    finally
    {
        busy.Value = false;
    }
});

void Press()
{
    error.Value = "";
    if (confirm != null || ask != null) asking.Value = true;
    else Run(null);
}

var tip = Computed(() => !allowed.Value ? Fleet.Needs(target) : title ?? "");
