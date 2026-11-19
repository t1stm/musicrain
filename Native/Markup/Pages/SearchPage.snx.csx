var term = Computed(() => Router.Query("term"));
var results = State(new List<SearchResult>());
var searching = State(false);
var nothing = Computed(() => !searching.Value && results.Value.Count == 0);
var missing = Computed(() => searching.Value ? Math.Max(0, 8 - results.Value.Count) : 0);

Effect(() =>
{
    var current = term.Value;
    App.SetTitle(current != "" ? $"{current} · musicrain" : "Search · musicrain");
    var cancel = new CancellationTokenSource();
    OnCleanup(cancel.Cancel);
    Untrack(() =>
    {
        results.Value = [];
        searching.Value = current != "";
    });
    if (current == "") return;
    Async.Run(async () =>
    {
        try
        {
            await foreach (var result in Songs.Search(current, cancel.Token))
                results.Value = [.. results.Peek, result];
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            App.Log.Debug("[Search] {Message}", exception.Message);
        }
        finally
        {
            if (!cancel.IsCancellationRequested) searching.Value = false;
        }
    });
});

(string Source, string Heading, string Tone)[] sections =
[
    ("Local", "In the library", "gold"),
    ("Deezer", "From Deezer", "deezer"),
    ("YouTube", "From YouTube", "plain"),
    ("Unknown", "From somewhere else", "plain")
];
