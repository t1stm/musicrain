App.SetTitle("Audit · Admin · musicrain");
var rows = State<List<AuditEntry>?>(null);
var error = State("");

void Load() => Async.Run(async () =>
{
    error.Value = "";
    try
    {
        rows.Value = await AdminApi.Audit();
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        error.Value = exception is AudioApiError ? exception.Message : "Could not read the audit log.";
    }
});

Effect(() =>
{
    _ = Fleet.Actions.Value;
    Untrack(Load);
});

static string Result(AuditEntry entry) => $"{entry.Status}{(entry.Error != null ? " " + entry.Error[..Math.Min(80, entry.Error.Length)] : "")}";
var numbered = Computed(() => (rows.Value ?? []).Select((entry, index) => (Entry: entry, Key: index)).ToList());
