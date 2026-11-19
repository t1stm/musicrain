using Musicrain.Core;
using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Markup;

/// <summary>
///     routes/(app)/+page.svelte's script: the roll, its history, the paste box, recently played and
///     the artist tally. Home.snx.xml only binds to it. Made inside the page's scope, so its effects,
///     computeds and requests end with the page.
/// </summary>
public sealed class HomeModel
{
    private readonly Scope _scope;
    private CancellationTokenSource? _pasteAbort;
    private Roll? _shown;
    private Roll? _landed;
    private int _asked;

    public HomeModel(Scope scope)
    {
        _scope = scope;
        Shares = Computed(() => RollSources.Shares((int)(Math.Round(LibraryPercent.Value / 5) * 5), RollSources.YouTube.Value,
            RollSources.Deezer.Value, Split.Value));
        HeroSource = Computed(() => Lib.SourceOf(Hero.Value?.Id).Name);
        HeroInLibrary = Computed(() => Hero.Value?.Id.StartsWith("audio://") ?? false);
        Online = Computed(() => Pills.Where(pill => (pill.Key == "youTube" ? Shares.Value.YouTube : Shares.Value.Deezer) > 0).ToList());
        Lit = Computed(() => Online.Value.Where(pill => pill.Name == HeroSource.Value).Select(pill => pill.Name).FirstOrDefault());

        Router.CloseOnBack(() => Pending.Value != null, () => Pending.Value = null);
        Router.StateChanged += OnBack;
        scope.OnDispose(() => Router.StateChanged -= OnBack);

        StartFirstRoll();
        StartArtists();
        Effect(() =>
        {
            var account = Account.Token.Value;
            Untrack(() => LoadRecent(account));
        });
    }

    // ── State ────────────────────────────────────────────────────────────────────────────────

    public State<SearchResult?> Hero { get; } = State<SearchResult?>(null);
    public State<bool> HeroLoading { get; } = State(true);
    public State<State<List<SearchResult?>>> Curated { get; } = State(State(Slots(30)));
    public State<State<List<SearchResult?>>> ArtistSongs { get; } = State(State(Slots(6)));
    public State<List<SearchResult>> RecentlyPlayed { get; } = State(new List<SearchResult>());
    public State<bool> Rolling { get; } = State(false);
    public State<bool> RollingPicks { get; } = State(false);
    public State<double> LibraryPercent { get; } = State((double)RollSources.FirstLibraryPercent);
    public State<bool> Split { get; } = State(false);
    public State<LocalVariant?> Variant { get; } = State<LocalVariant?>(null);

    /// <summary>"play" or "queue" while the listener chooses between the roll and its library copy.</summary>
    public State<string?> Pending { get; } = State<string?>(null);

    public State<string> PastedQuery { get; } = State("");
    public State<bool> Resolving { get; } = State(false);
    public State<string> PasteMessage { get; } = State("");
    public State<string> PasteError { get; } = State("");
    public State<List<SearchResult>> PasteTracks { get; } = State(new List<SearchResult>());
    public State<List<(string Name, int Count)>> Artists { get; } = State(new List<(string Name, int Count)>());
    public State<bool> ArtistsLoading { get; } = State(true);
    public State<bool> AllArtists { get; } = State(false);

    public Computed<(int Library, int YouTube, int Deezer)> Shares { get; }
    public Computed<string> HeroSource { get; }
    public Computed<bool> HeroInLibrary { get; }

    public sealed record Pill(string Key, string Name, string Tone, State<bool> On);

    public static readonly Pill[] Pills =
    [
        new("youTube", "YouTube", "ember", RollSources.YouTube),
        new("deezer", "Deezer", "deezer", RollSources.Deezer)
    ];

    /// <summary>The online sides the roll can come from now.</summary>
    public Computed<List<Pill>> Online { get; }

    /// <summary>The online side this roll came from, if it did.</summary>
    public Computed<string?> Lit { get; }

    private static List<SearchResult?> Slots(int count) => Enumerable.Repeat<SearchResult?>(null, count).ToList();

    public static string FormatOf(SearchResult? song)
    {
        if (song?.Id.StartsWith("audio://") != true || song.ContentUrl == null) return "";
        var extension = Path.GetExtension(song.ContentUrl.Split('?')[0]).TrimStart('.');
        return extension.Length is >= 2 and <= 4 ? extension.ToUpperInvariant() : "";
    }

    // ── Rolls ────────────────────────────────────────────────────────────────────────────────

    private static async Task Fill(State<List<SearchResult?>> slots, IAsyncEnumerable<SearchResult> stream)
    {
        var index = 0;
        try
        {
            await foreach (var song in stream)
            {
                var at = index++;
                var list = slots.Peek.ToList();
                if (at < list.Count) list[at] = song;
                else list.Add(song);
                slots.Value = list;
            }
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or TaskCanceledException)
        {
            App.Log.Debug("[Home] Fill: {Message}", exception.Message);
        }
        finally
        {
            if (index < slots.Peek.Count) slots.Value = slots.Peek.Take(index).ToList();
        }
    }

    private void Show(Roll roll)
    {
        _shown = roll;
        Hero.Value = roll.Hero;
        ArtistSongs.Value = roll.ArtistSongs;
        Curated.Value = roll.Picks;
        Variant.Value = roll.Variant;
        Pending.Value = null;
        HeroLoading.Value = false;
    }

    private void PushRoll(Roll roll)
    {
        if (_landed != null && Router.State is not int) Router.ReplaceState(RollHistory.Record(_landed));
        Show(roll);
        Router.PushState(RollHistory.Record(roll));
    }

    /// <summary>Back and forward through the rolls.</summary>
    private void OnBack()
    {
        if (Router.Path != "/" || Router.State is not int index) return;
        if (RollHistory.At(index) is { } roll && roll != _shown) Show(roll);
    }

    private async Task LookUpVariant(SearchResult song, Roll roll)
    {
        LocalVariant? found = null;
        try
        {
            found = await Songs.LocalVariantOf(song);
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            // A suggestion that fails to load is a hero with no prompt, never an error.
        }

        roll.Variant = found;
        if (_shown == roll) Variant.Value = found;
    }

    private void StartFirstRoll()
    {
        // Coming back to this page lands on the history entry it left on, with that entry's roll.
        if (Router.State is int entry && RollHistory.At(entry) is { } previous)
        {
            Show(previous);
            return;
        }

        var token = _scope.Token;
        var first = new Roll { ArtistSongs = ArtistSongs.Peek, Picks = Curated.Peek };
        _shown = first;
        _landed = first;
        var shares = RollSources.Shares(RollSources.FirstLibraryPercent, RollSources.YouTube.Peek, RollSources.Deezer.Peek, false);
        Async.Run(() => Fill(first.Picks, Songs.StreamRandom(30, shares.YouTube / 100d, shares.Deezer / 100d, token)));
        Async.Run(async () =>
        {
            SearchResult? song = null;
            try
            {
                song = (await Songs.Random(1, shares.YouTube / 100d, shares.Deezer / 100d, token)).FirstOrDefault();
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or TaskCanceledException)
            {
                App.Log.Debug("[Home] Hero: {Message}", exception.Message);
            }

            first.Hero = song;
            if (_shown == first)
            {
                Hero.Value = song;
                HeroLoading.Value = false;
            }

            if (song == null)
            {
                first.ArtistSongs.Value = [];
                return;
            }

            Async.Run(() => LookUpVariant(song, first));
            await Fill(first.ArtistSongs, Songs.ArtistLocal(Lib.HeroArtist(song.Artist), token));
        });
    }

    /// <summary>The tally is sorted by count, so it is drained first and shown once.</summary>
    private void StartArtists()
    {
        var token = _scope.Token;
        Async.Run(async () =>
        {
            var tally = new Dictionary<string, int>();
            try
            {
                await foreach (var song in Songs.StreamRandom(200, cancel: token))
                    if (!string.IsNullOrEmpty(song.Artist))
                        tally[song.Artist] = tally.GetValueOrDefault(song.Artist) + 1;
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or TaskCanceledException)
            {
                App.Log.Debug("[Home] Artists: {Message}", exception.Message);
            }

            Artists.Value = tally.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.CurrentCulture)
                .Select(pair => (pair.Key, pair.Value)).ToList();
            ArtistsLoading.Value = false;
        });
    }

    /// <summary>The row is a convenience: no history service, no row. Only the newest answer lands.</summary>
    private void LoadRecent(string? account)
    {
        var mine = ++_asked;
        Async.Run(async () =>
        {
            try
            {
                var recent = await HistoryApi.Recent(account);
                var tracks = await HistoryApi.Resolve(recent.Select(play => play.TrackId));
                if (mine != _asked) return;
                RecentlyPlayed.Value = recent.Where(play => tracks.ContainsKey(play.TrackId)).Select(play => tracks[play.TrackId])
                    .DistinctBy(track => track.Id).ToList();
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or System.Text.Json.JsonException)
            {
                App.Log.Debug("[Home] Recent: {Message}", exception.Message);
            }
        });
    }

    public void RollAgain() => Async.Run(async () =>
    {
        if (Rolling.Peek) return;
        Rolling.Value = true;
        Split.Value = true;
        try
        {
            var (_, youTube, deezer) = Shares.Peek;
            var next = (await Songs.Random(1, youTube / 100d, deezer / 100d)).FirstOrDefault();
            var roll = new Roll { Hero = next, ArtistSongs = new State<List<SearchResult?>>(Slots(6)), Picks = Curated.Peek, Variant = null };
            PushRoll(roll);
            if (next != null)
            {
                Async.Run(() => LookUpVariant(next, roll));
                Async.Run(() => Fill(roll.ArtistSongs, Songs.ArtistLocal(Lib.HeroArtist(next.Artist))));
            }
            else
            {
                roll.ArtistSongs.Value = [];
            }
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            App.Log.Debug("[Home] Roll: {Message}", exception.Message);
        }
        finally
        {
            Rolling.Value = false;
        }
    });

    public void RollPicks() => Async.Run(async () =>
    {
        if (RollingPicks.Peek) return;
        RollingPicks.Value = true;
        Split.Value = true;
        var roll = new Roll { Hero = Hero.Peek, ArtistSongs = ArtistSongs.Peek, Picks = new State<List<SearchResult?>>(Slots(30)), Variant = Variant.Peek };
        PushRoll(roll);
        var (_, youTube, deezer) = Shares.Peek;
        await Fill(roll.Picks, Songs.StreamRandom(30, youTube / 100d, deezer / 100d));
        RollingPicks.Value = false;
    });

    // ── Play, queue and the library copy ─────────────────────────────────────────────────────

    private static void Act(string which, SearchResult picked)
    {
        var song = picked with { Origin = new Origin("home-roll") };
        if (which == "play") Queue.PlayNow(song);
        else Queue.Add(song);
    }

    public void Press(string which)
    {
        if (Hero.Peek is not { } song) return;
        if (Variant.Peek != null)
        {
            Pending.Value = which;
            return;
        }

        Act(which, song);
    }

    public void Choose(bool useVariant)
    {
        var song = useVariant ? Variant.Peek?.Result : Hero.Peek;
        var which = Pending.Peek;
        Pending.Value = null;
        if (song != null && which != null) Act(which, song);
    }

    /// <summary>The prompt's words for the library copy the roll has: eyebrow, line, and the two choices.</summary>
    public (string Eyebrow, string Line, string Rendition, bool Weak, string Library, string Rolled) Prompt()
    {
        var variant = Variant.Value!;
        var verb = Pending.Value == "play" ? "Play" : "Add";
        var rendition = string.Join(' ', variant.YouTubeTags);
        var delta = variant.DurationDeltaSeconds;
        var deltaText = delta == 0 ? "" : $"{Math.Abs(delta)}s {(delta < 0 ? "shorter" : "longer")}";
        var eyebrow = variant.Match == "variant" ? "The original is in the library" : variant.Match == "weak" ? "Possibly the same track" : "In the library";
        var line = string.Join(" · ", new[]
        {
            $"{variant.Result.Name} — {variant.Result.Artist}", FormatOf(variant.Result), Lib.TimeString(Lib.SpanSeconds(variant.Result.Duration)), variant.Match == "weak" ? deltaText : ""
        }.Where(part => part != ""));
        var tagged = variant.Match == "variant" && rendition != "";
        return (eyebrow, line + (tagged ? " · this one is " : ""), tagged ? rendition : "", variant.Match == "weak",
            $"{verb} the {(variant.Match == "variant" ? "original" : "library copy")}",
            $"{verb} the {(tagged ? rendition : HeroSource.Value)} one");
    }

    // ── The paste box ────────────────────────────────────────────────────────────────────────

    private void PlayPasted(SearchResult pasted)
    {
        var song = pasted with { Origin = new Origin("link") };
        if (PasteTracks.Peek.Count == 0) Queue.PlayNow(song);
        else Queue.Add(song);
        PasteTracks.Value = [.. PasteTracks.Peek, song];
    }

    public void CancelPaste() => _pasteAbort?.Cancel();

    public void ResolvePaste() => Async.Run(async () =>
    {
        var value = PastedQuery.Peek.Trim();
        if (value == "" || Resolving.Peek) return;
        Resolving.Value = true;
        PasteError.Value = "";
        PasteMessage.Value = "";
        PasteTracks.Value = [];
        var controller = new CancellationTokenSource();
        _pasteAbort = controller;
        try
        {
            var resolved = (await Songs.FindQueryType(value, controller.Token))!;
            if (resolved.Kind == "search")
            {
                Router.Goto($"/search?term={Url.Escape(resolved.Query)}");
                return;
            }

            if (!Songs.IsPlaylist(resolved))
            {
                PlayPasted(resolved.Result!);
                PasteMessage.Value = $"Playing {resolved.Result!.Name}.";
            }
            else
            {
                await foreach (var track in Songs.Search(resolved.Query, controller.Token)) PlayPasted(track);
                PasteMessage.Value = PasteTracks.Peek.Count == 0 ? "That playlist did not contain any playable tracks." : $"Added {PasteTracks.Peek.Count} tracks.";
            }

            PastedQuery.Value = "";
        }
        catch (OperationCanceledException)
        {
            PasteMessage.Value = $"Stopped. {PasteTracks.Peek.Count} tracks added.";
        }
        catch (AudioApiError error)
        {
            PasteError.Value = error.Message;
        }
        catch (HttpRequestException)
        {
            PasteError.Value = "Could not resolve that link. Please try again.";
        }
        finally
        {
            Resolving.Value = false;
            _pasteAbort = null;
        }
    });
}
