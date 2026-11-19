App.SetTitle("Browse · musicrain");
var root = State<BrowseLevel?>(null);
var loading = State(true);
var token = Scope!.Token;
Async.Run(async () =>
{
    try
    {
        root.Value = await Songs.Browse("", token);
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException or TaskCanceledException)
    {
        App.Log.Debug("[Browse] {Message}", exception.Message);
    }

    loading.Value = false;
});
var origin = new Origin("browse");
