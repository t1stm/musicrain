App.SetTitle("History · musicrain");
var rows = State(new List<(Play Play, SearchResult Track)>());
var next = State<string?>(null);
var done = State(false);
var loading = State(false);
var failed = State(false);
var generation = 0;

async Task More()
{
    if (loading.Peek || done.Peek) return;
    var asked = generation;
    loading.Value = true;
    failed.Value = false;
    try
    {
        var page = await HistoryApi.List(Account.Token.Peek, next.Peek);
        var tracks = await HistoryApi.Resolve(page.Plays.Select(play => play.TrackId));
        if (asked != generation) return;
        rows.Value = [.. rows.Peek, .. page.Plays.Where(play => tracks.ContainsKey(play.TrackId)).Select(play => (play, tracks[play.TrackId]))];
        next.Value = page.Next;
        done.Value = page.Next == null;
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        if (asked != generation) return;
        if (exception is AudioApiError api) Account.Reject(api.Status);
        failed.Value = true;
    }
    finally
    {
        if (asked == generation) loading.Value = false;
    }
}

Effect(() =>
{
    _ = Account.Token.Value;
    Untrack(() =>
    {
        generation++;
        rows.Value = [];
        next.Value = null;
        done.Value = false;
        loading.Value = false;
        Async.Run(More);
    });
});

static string DayLabel(DateTime date)
{
    var today = DateTime.Today;
    if (date.Date == today) return "Today";
    if (date.Date == today.AddDays(-1)) return "Yesterday";
    return date.Year == today.Year ? date.ToString("dddd, d MMMM") : date.ToString("dddd, d MMMM yyyy");
}

static DateTime Local(string iso) => DateTimeOffset.TryParse(iso, out var at) ? at.LocalDateTime : DateTime.Now;

var days = Computed(() => rows.Value.GroupBy(row => Local(row.Play.StartedUtc).Date)
    .Select(group => (Day: group.Key, Label: DayLabel(group.Key), Rows: group.Select(row => (row.Play, row.Track, At: Local(row.Play.StartedUtc).ToString("HH:mm"))).ToList()))
    .ToList());

FlexPanel page = null!;
void NearEnd()
{
    if (page.MaxScrollY - page.ScrollY > 1200) return;
    if (done.Peek || loading.Peek || failed.Peek) return;
    Frame.Post(() => Async.Run(More));
}
var origin = new Origin("history");
