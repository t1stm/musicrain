// playlist/ReplacePicker.svelte: search for another version of the track.
var item = track;
var draft = State($"{Lib.HeroArtist(item.Artist)} {item.Name}");
var term = State(draft.Peek);
var results = State(new List<SearchResult>());
var searching = State(true);
var failed = State(false);

Effect(() =>
{
    var current = term.Value;
    var cancel = new CancellationTokenSource();
    OnCleanup(cancel.Cancel);
    Untrack(() =>
    {
        results.Value = [];
        searching.Value = true;
        failed.Value = false;
    });
    Async.Run(async () =>
    {
        try
        {
            await foreach (var result in Songs.Search(current, cancel.Token))
                results.Value = [.. results.Peek, result];
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            failed.Value = true;
        }
        finally
        {
            if (!cancel.IsCancellationRequested) searching.Value = false;
        }
    });
});

void Search()
{
    if (draft.Peek.Trim() != "") term.Value = draft.Peek.Trim();
}

var rows = Computed(() => results.Value.Select((result, index) => (Result: result, Key: result.Id + index)).ToList());
