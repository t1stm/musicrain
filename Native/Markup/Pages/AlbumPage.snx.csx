var artist = Computed(() => Router.Query("artist").Trim());
var album = Computed(() => Router.Query("album").Trim());
var tracks = State(new List<SearchResult>());
var loading = State(true);
var length = Computed(() => Lib.TimeString(tracks.Value.Sum(track => Lib.SpanSeconds(track.Duration))));
var numbered = Computed(() => tracks.Value.Select((track, index) => (Track: track, Number: index + 1, Key: track.Id + index)).ToList());

Effect(() =>
{
    var currentArtist = artist.Value;
    var currentAlbum = album.Value;
    App.SetTitle(currentAlbum != "" ? $"{currentAlbum} · musicrain" : "Album · musicrain");
    var cancel = new CancellationTokenSource();
    OnCleanup(cancel.Cancel);
    Untrack(() =>
    {
        tracks.Value = [];
        loading.Value = currentArtist != "" && currentAlbum != "";
    });
    if (currentArtist == "" || currentAlbum == "") return;
    Async.Run(async () =>
    {
        try
        {
            await foreach (var track in Songs.Album(currentArtist, currentAlbum, cancel.Token))
                tracks.Value = [.. tracks.Peek, track with { Origin = new Origin("album", $"{currentArtist} — {currentAlbum}") }];
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            App.Log.Debug("[Album] {Message}", exception.Message);
        }
        finally
        {
            if (!cancel.IsCancellationRequested) loading.Value = false;
        }
    });
});

void QueueAll()
{
    foreach (var track in tracks.Peek) Queue.Add(track);
}

string Count() => $" · {(loading.Value ? "…" : tracks.Value.Count.ToString())} {(tracks.Value.Count == 1 && !loading.Value ? "track" : "tracks")}{(loading.Value ? "" : $" · {length.Value}")}";
