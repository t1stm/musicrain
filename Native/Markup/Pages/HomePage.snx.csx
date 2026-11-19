// routes/(app)/+page.svelte. The page's state and moves are in HomeModel.cs.
App.SetTitle("musicrain");
var home = new HomeModel(Scope!);
var phone = Computed(() => !Context.Viewport.Small.Value);
var artistOrigin = Computed(() => new Origin("artist", home.Hero.Value != null ? Lib.HeroArtist(home.Hero.Value.Artist) : null));
var artistSlots = Computed(() => home.ArtistSongs.Value.Value.Select((song, slot) => (Song: song, Slot: slot)).ToList());
// grid-flow-col over two rows: columns of two. The columns are plain numbers, so a slot that
// fills rebuilds its own card, not its column.
var pickColumns = Computed(() => Enumerable.Range(0, (home.Curated.Value.Value.Count + 1) / 2).ToList());
List<(SearchResult? Song, int Slot)> PicksIn(int column) =>
    home.Curated.Value.Value.Skip(column * 2).Take(2).Select((song, index) => (song, column * 2 + index)).ToList();
var shownArtists = Computed(() => phone.Value && !home.AllArtists.Value ? home.Artists.Value.Take(12).ToList() : home.Artists.Value);
var pasting = Computed(() => home.Resolving.Value || home.PasteTracks.Value.Count > 0);
var tape = Computed(() => home.PasteTracks.Value.Select((track, index) => (Track: track, Index: index, Key: track.Id + index)).ToList());

// The odds bar: library on the left in gold, the online side flooding with its service's colour.
var odds = Computed(() =>
{
    var share = home.Shares.Value;
    var list = home.Online.Value;
    var lit = home.Lit.Value;
    float firstShare = 1;
    if (list.Count == 2)
        firstShare = lit != null ? (lit == list[0].Name ? 1 : 0) : (float)share.YouTube / Math.Max(1, share.YouTube + share.Deezer);
    var online = 100 - share.Library;
    return (Library: (float)share.Library, First: list.Count > 0 ? online * firstShare : 0f,
        Second: list.Count > 1 ? online * (1 - firstShare) : 0f,
        FirstTone: list.Count > 0 ? list[0].Tone : "", SecondTone: list.Count > 1 ? list[1].Tone : "");
});

static LiteralOrComputable Pct(float value) => LiteralOrComputable.Percent(value);

FlexPanel tapeList = null!;
OnMount(() => Effect(() =>
{
    if (home.PasteTracks.Value.Count > 0)
        Frame.After(1, () =>
        {
            if (tapeList is { IsDisposed: false }) tapeList.ScrollY = 1e9f;
        });
}));
