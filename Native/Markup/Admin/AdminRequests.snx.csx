var targetName = target;
var rows = State<List<RequestRow>?>(null);
var error = State("");

void Load() => Async.Run(async () =>
{
    error.Value = "";
    try
    {
        var list = await AdminApi.Requests(targetName);
        list.Reverse();
        rows.Value = list;
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        error.Value = exception is AudioApiError ? exception.Message : "Could not read the requests.";
    }
});

Load();
var numbered = Computed(() => (rows.Value ?? []).Select((row, index) => (Row: row, Key: index)).ToList());
