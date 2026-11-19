using Musicrain.Core;
using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Markup;

/// <summary>
///     routes/(app)/playlist/+page.svelte's script: the playlist, its edits (saved one at a time,
///     each from the revision the one before left), sharing and the cover. PlaylistPage.snx.xml
///     binds to it.
/// </summary>
public sealed class PlaylistModel
{
    private readonly string _id;
    private Task _saving = Task.CompletedTask;
    private int _pendingEdits;

    /// <summary>Made inside the scope that owns it: its effects, computeds and listeners end with that.</summary>
    public PlaylistModel(string id)
    {
        var scope = Scope.Current!;
        _id = id;
        Tracks = Computed(() => Playlist.Value?.Tracks ?? []);
        Mine = Computed(() => Playlist.Value != null && Playlist.Value.Owner == Account.Username.Value);
        CanEdit = Computed(() => Mine.Value || (Playlist.Value != null && Playlist.Value.Collaborators.Any(name => Same(name, Account.Username.Value))));
        Shared = Computed(() => (Playlist.Value?.Collaborators.Count ?? 0) > 0);
        Length = Computed(() => Lib.TimeString(Lib.SpanSeconds(Playlist.Value?.Duration ?? "00:00:00")));
        Rows = Computed(() =>
        {
            var tracks = Tracks.Value;
            var keys = Lib.KeysOf(tracks);
            return tracks.Take(Shown.Value).Select((track, index) => new Row(track, index, keys[index] + "@" + index)).ToList();
        });

        Router.CloseOnBack(() => Renaming.Value, () => Renaming.Value = false);
        Router.CloseOnBack(() => ConfirmingDelete.Value, () => ConfirmingDelete.Value = false);
        Router.CloseOnBack(() => Sharing.Value, () => Sharing.Value = false);

        Effect(() => App.SetTitle(Playlist.Value is { } playlist ? $"{playlist.Name} · musicrain" : "Playlist · musicrain"));
        Effect(() =>
        {
            var token = Account.Token.Value;
            if (_id == "") return;
            var live = true;
            OnCleanup(() => live = false);
            Async.Run(() => Load(token, () => live));
        });
        Effect(() =>
        {
            if (Sharing.Value && !Friends.Loaded) Async.Run(Friends.Load);
        });

        App.FilesDropped += Dropped;
        scope.OnDispose(() => App.FilesDropped -= Dropped);
    }

    public sealed record Row(SearchResult Track, int Index, string Key);

    public State<Playlist?> Playlist { get; } = State<Playlist?>(null);
    public State<bool> Missing { get; } = State(false);
    public State<bool> Renaming { get; } = State(false);
    public State<bool> ConfirmingDelete { get; } = State(false);
    public State<bool> Sharing { get; } = State(false);
    public State<string> DraftName { get; } = State("");
    public State<bool> Stale { get; } = State(false);
    public State<int> Shown { get; } = State(Lib.Step);
    public State<bool> ChoosingCover { get; } = State(false);

    public Computed<List<SearchResult>> Tracks { get; }
    public Computed<bool> Mine { get; }
    public Computed<bool> CanEdit { get; }
    public Computed<bool> Shared { get; }
    public Computed<string> Length { get; }
    public Computed<List<Row>> Rows { get; }

    public static readonly IReadOnlyList<(string Value, string Label)> Visibilities =
        [("private", "Private"), ("friends", "Friends"), ("public", "Public")];

    private static bool Same(string? first, string? second) => first != null && second != null && string.Equals(first, second, StringComparison.OrdinalIgnoreCase);

    public string AddedBy(SearchResult track)
    {
        var who = track.AddedBy ?? Playlist.Peek?.Owner ?? "";
        return Same(who, Account.Username.Peek) ? "you" : who;
    }

    public string Facts() => Playlist.Value is not { } playlist
        ? ""
        : $"{playlist.TrackCount} {(playlist.TrackCount == 1 ? "track" : "tracks")} · {Length.Value} · {playlist.Visibility}{(Shared.Value ? $" · {playlist.Collaborators.Count} can edit" : "")}";

    public string VisibilityNote() => Playlist.Value?.Visibility switch
    {
        "friends" => "Your friends can open it. Nobody else can.",
        "public" => "Anyone with the link can open it, and it shows under Playlists.",
        _ => "Only you, and the friends who can edit it."
    };

    private async Task Load(string? token, Func<bool>? live = null)
    {
        try
        {
            var found = await Playlists.Get(_id, token);
            if (live?.Invoke() == false) return;
            if (found.Id != Playlist.Peek?.Id) Shown.Value = Lib.Step;
            Playlist.Value = found;
            Missing.Value = false;
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            if (live?.Invoke() != false) Missing.Value = true;
        }
    }

    // ── Track edits ──────────────────────────────────────────────────────────────────────────

    private void Commit(List<SearchResult> next)
    {
        if (Playlist.Peek is not { } playlist) return;
        var pid = playlist.Id;
        Playlist.Value = playlist with { Tracks = next, TrackCount = next.Count };
        Stale.Value = false;
        _pendingEdits++;
        var before = _saving;
        _saving = Run();
        return;

        async Task Run()
        {
            await before;
            _pendingEdits--;
            if (Stale.Peek || Playlist.Peek?.Id != pid) return;
            var current = Playlist.Peek!;
            var (saved, isStale) = await PlaylistStore.Update(pid, new PlaylistEdit { Tracks = current.Tracks, Revision = current.Revision });
            if (isStale)
            {
                Stale.Value = true;
                await Load(Account.Token.Peek);
            }
            else if (saved != null && Playlist.Peek != null)
            {
                Playlist.Value = _pendingEdits == 0 ? saved : Playlist.Peek with { Revision = saved.Revision };
            }
        }
    }

    public void Remove(int index) => Commit(Tracks.Peek.Where((_, at) => at != index).ToList());

    public void ReplaceAt(int index, SearchResult result)
    {
        var next = Tracks.Peek.ToList();
        next[index] = Lib.ToSnapshot(result);
        Commit(next);
    }

    public void Move(int from, int to)
    {
        var next = Tracks.Peek.ToList();
        var moved = next[from];
        next.RemoveAt(from);
        next.Insert(to, moved);
        Commit(next);
    }

    public SearchResult Queued(SearchResult track) => track with { Origin = new Origin("playlist", Playlist.Peek?.Id) };

    public void PlayAll() => Queue.ReplaceWith(Tracks.Peek.Select(Queued));

    public void QueueAll()
    {
        foreach (var track in Tracks.Peek) Queue.Add(Queued(track));
    }

    // ── Owner's moves ────────────────────────────────────────────────────────────────────────

    public void ToggleRename()
    {
        DraftName.Value = Playlist.Peek?.Name ?? "";
        Renaming.Value = !Renaming.Peek;
    }

    public void SubmitRename() => Async.Run(async () =>
    {
        if (Playlist.Peek is not { } playlist || DraftName.Peek.Trim() == "") return;
        var (saved, _) = await PlaylistStore.Update(playlist.Id, new PlaylistEdit { Name = DraftName.Peek.Trim() });
        if (saved != null && Playlist.Peek != null) Playlist.Value = Playlist.Peek with { Name = saved.Name };
        Renaming.Value = false;
    });

    public void SetVisibility(string visibility) => Async.Run(async () =>
    {
        if (Playlist.Peek is not { } playlist) return;
        var was = playlist.Visibility;
        Playlist.Value = playlist with { Visibility = visibility };
        var (saved, isStale) = await PlaylistStore.Update(playlist.Id, new PlaylistEdit { Visibility = visibility });
        if (Playlist.Peek == null) return;
        if (saved != null && !isStale) Playlist.Value = Playlist.Peek with { Visibility = saved.Visibility };
        else if (Playlist.Peek.Visibility == visibility) Playlist.Value = Playlist.Peek with { Visibility = was };
    });

    public bool IsEditor(string name) => Playlist.Value?.Collaborators.Any(editor => Same(editor, name)) == true;

    private static List<string> Toggled(List<string> list, string name, bool on) =>
        on ? [.. list, name] : list.Where(editor => !Same(editor, name)).ToList();

    public void SetEditor(string name, bool on) => Async.Run(async () =>
    {
        if (Playlist.Peek is not { } playlist) return;
        var collaborators = Toggled(playlist.Collaborators, name, on);
        Playlist.Value = playlist with { Collaborators = collaborators };
        var (saved, isStale) = await PlaylistStore.Update(playlist.Id, new PlaylistEdit { Collaborators = collaborators });
        if (Playlist.Peek == null) return;
        if (saved != null && !isStale) Playlist.Value = Playlist.Peek with { Collaborators = saved.Collaborators };
        else if (Untrack(() => IsEditor(name)) == on)
            Playlist.Value = Playlist.Peek with { Collaborators = Toggled(Playlist.Peek.Collaborators, name, !on) };
    });

    public void Delete() => Async.Run(async () =>
    {
        if (Playlist.Peek is { } playlist) await PlaylistStore.Remove(playlist.Id);
        Router.Goto("/playlists");
    });

    /// <summary>A browser's file input: Sundex's own picker, or a file dropped on the window.</summary>
    public void ChooseCover(string path) => Async.Run(async () =>
    {
        if (Playlist.Peek is not { } playlist || !File.Exists(path)) return;
        var url = await PlaylistStore.SetCover(playlist.Id, path);
        if (url != null && Playlist.Peek != null)
            Playlist.Value = Playlist.Peek with { CoverUrl = url, UpdatedUtc = DateTimeOffset.UtcNow.ToString("O") };
        ChoosingCover.Value = false;
    });

    private void Dropped(string[] files)
    {
        if (Untrack(() => Mine.Value) && files.Length > 0) ChooseCover(files[0]);
    }
}
