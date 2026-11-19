// Three sources side by side as tabs; the first one with anything in it is shown, until the
// listener picks one.
var term = Computed(() => Router.Query("term").Trim());
(string Side, string Long, string Short, string Noun)[] tabs =
[
    ("library", "In the library", "Library", "library"),
    ("deezer", "From Deezer", "Deezer", "Deezer"),
    ("youtube", "From YouTube", "YouTube", "YouTube")
];
var results = tabs.ToDictionary(tab => tab.Side, _ => State(new List<SearchResult>()));
var loading = tabs.ToDictionary(tab => tab.Side, _ => State(false));
var active = State("library");
var chosen = false;

void Settle()
{
    if (chosen) return;
    var at = Array.FindIndex(tabs, tab => tab.Side == active.Peek);
    while (at < tabs.Length - 1 && !loading[tabs[at].Side].Peek && results[tabs[at].Side].Peek.Count == 0) at++;
    active.Value = tabs[at].Side;
}

Effect(() =>
{
    var current = term.Value;
    App.SetTitle(current != "" ? $"{current} · musicrain" : "Artist · musicrain");
    var cancel = new CancellationTokenSource();
    OnCleanup(cancel.Cancel);
    Untrack(() =>
    {
        chosen = false;
        active.Value = "library";
        foreach (var tab in tabs)
        {
            results[tab.Side].Value = [];
            loading[tab.Side].Value = current != "";
        }
    });
    if (current == "") return;
    foreach (var (side, stream) in new (string, Func<CancellationToken, IAsyncEnumerable<SearchResult>>)[]
             {
                 ("library", token => Songs.ArtistLocal(current, token)), ("deezer", token => Songs.ArtistDeezer(current, token)),
                 ("youtube", token => Songs.ArtistYouTube(current, token))
             })
        Async.Run(async () =>
        {
            try
            {
                await foreach (var result in stream(cancel.Token))
                    results[side].Value = [.. results[side].Peek, result];
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
            {
                App.Log.Debug("[Artist] {Message}", exception.Message);
            }
            finally
            {
                if (!cancel.IsCancellationRequested)
                {
                    loading[side].Value = false;
                    Settle();
                }
            }
        });
});

void Pick(string side)
{
    chosen = true;
    active.Value = side;
}

string TabLabel((string Side, string Long, string Short, string Noun) tab) =>
    $"{(Context.Viewport.Small.Value ? tab.Long : tab.Short)} · {(loading[tab.Side].Value ? "…" : results[tab.Side].Value.Count.ToString())}";
var rows = Computed(() => results[active.Value].Value);
var busy = Computed(() => loading[active.Value].Value);
var missing = Computed(() => busy.Value ? Math.Max(0, 8 - rows.Value.Count) : 0);
var noun = Computed(() => tabs.First(tab => tab.Side == active.Value).Noun);
