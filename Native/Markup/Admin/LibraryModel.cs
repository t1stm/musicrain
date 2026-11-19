using System.Text.Json;
using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;
using KV = System.Collections.Generic.KeyValuePair<string, string>;

namespace Musicrain.Markup;

/// <summary>
///     The library service's editor: search, pick, edit one song or a batch of them, and re-read
///     covers. SvcLibrary.snx.xml binds to it.
/// </summary>
public sealed class LibraryModel
{
    private readonly string _name;

    public LibraryModel(string name)
    {
        _name = name;
        Allowed = Computed(() => Fleet.May(_name));
        Chosen = Computed(() => (Rows.Value ?? []).Where(row => Picked.Value.Contains(row.Text("id") ?? "")).ToList());
        All = Computed(() => Rows.Value is { Count: > 0 } list && Picked.Value.Count == list.Count);
        Load();
    }

    public State<string> Query { get; } = State("");
    public State<List<JsonView>?> Rows { get; } = State<List<JsonView>?>(null);
    public State<string> LoadError { get; } = State("");
    public State<HashSet<string>> Picked { get; } = State(new HashSet<string>());
    public State<string?> Editing { get; } = State<string?>(null);
    public State<string> SingleTitles { get; } = State("");
    public State<string> SingleArtists { get; } = State("");
    public State<string> SingleAlbum { get; } = State("");
    public State<Lib.BatchValues?> Batch { get; } = State<Lib.BatchValues?>(null);
    public State<string> DraftTitles { get; } = State("");
    public State<string> DraftArtists { get; } = State("");
    public State<string> DraftAlbum { get; } = State("");
    public State<string> Progress { get; } = State("");
    public State<(string Text, bool Failed)?> Note { get; } = State<(string Text, bool Failed)?>(null);
    public State<bool> Confirming { get; } = State(false);
    public State<List<string>> Summary { get; } = State(new List<string>());

    public Computed<bool> Allowed { get; }
    public Computed<List<JsonView>> Chosen { get; }
    public Computed<bool> All { get; }

    public string? Reason() => Allowed.Value ? null : Fleet.Needs(_name);

    private static string Lines(IEnumerable<string> values) => string.Join('\n', values);
    private static string First(JsonView song, string list) => song.Strings(list).FirstOrDefault() ?? "—";
    private static KV Pair(string key, object? value) => AdminModel.Pair(key, value);

    public void Load() => Async.Run(async () =>
    {
        LoadError.Value = "";
        try
        {
            var answer = await AdminApi.Read<JsonElement>(_name, "library", [Pair("take", 200), Pair("q", Query.Peek)]);
            Rows.Value = answer.EnumerateArray().Select(row => new JsonView(row)).ToList();
            Picked.Value = [];
            Batch.Value = null;
            Editing.Value = null;
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            LoadError.Value = exception.Message;
        }
    });

    public void Pick(string id, bool on)
    {
        var set = new HashSet<string>(Picked.Peek);
        if (on) set.Add(id);
        else set.Remove(id);
        Picked.Value = set;
        if (set.Count == 0) Batch.Value = null;
    }

    public void PickAll()
    {
        var list = Rows.Peek ?? [];
        Picked.Value = All.Peek ? [] : list.Select(row => row.Text("id") ?? "").ToHashSet();
        if (Picked.Peek.Count == 0) Batch.Value = null;
    }

    public void Edit(JsonView song)
    {
        Editing.Value = song.Text("id");
        Batch.Value = null;
        SingleTitles.Value = Lines(song.Strings("titles"));
        SingleArtists.Value = Lines(song.Strings("artists"));
        SingleAlbum.Value = song.Text("album") ?? "";
    }

    private void Replace(JsonView saved) => Rows.Value = (Rows.Peek ?? []).Select(row => row.Text("id") == saved.Text("id") ? saved : row).ToList();

    private static List<KV> Each(string key, string text) =>
        text.Split('\n').Select(line => line.Trim()).Where(line => line != "").Select(line => new KV(key, line)).ToList();

    public void SaveSingle(JsonView song) => Async.Run(async () =>
    {
        var fields = new List<KV> { Pair("id", song.Text("id")) };
        fields.AddRange(Each("title", SingleTitles.Peek));
        fields.AddRange(Each("artist", SingleArtists.Peek));
        fields.Add(Pair("album", SingleAlbum.Peek.Trim()));
        Note.Value = null;
        try
        {
            Replace(new JsonView(await Fleet.Act<JsonElement>(_name, "edit-song", fields)));
            Editing.Value = null;
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            Note.Value = ($"Saving failed: {exception.Message}", true);
        }
    });

    public void OpenBatch()
    {
        var list = Chosen.Peek;
        var opened = new Lib.BatchValues(
            Lib.Shared(list, song => Lines(song.Strings("titles"))),
            Lib.Shared(list, song => Lines(song.Strings("artists"))),
            Lib.Shared(list, song => song.Text("album") ?? ""));
        Batch.Value = opened;
        DraftTitles.Value = opened.Titles;
        DraftArtists.Value = opened.Artists;
        DraftAlbum.Value = opened.Album;
        Editing.Value = null;
        Note.Value = null;
    }

    private Lib.BatchValues Draft() => new(DraftTitles.Peek, DraftArtists.Peek, DraftAlbum.Peek);

    public void AskBatch()
    {
        var result = Lib.BatchFields(Batch.Peek!, Draft());
        if (result.Error != null)
        {
            Note.Value = (result.Error, true);
            return;
        }

        if (result.Summary.Count == 0)
        {
            Note.Value = ("Nothing was changed, so nothing was written.", false);
            return;
        }

        Summary.Value = result.Summary;
        Confirming.Value = true;
    }

    public string ConfirmMessage() => $"Apply to {Picked.Peek.Count} song(s)?\n\n{string.Join('\n', Summary.Peek)}\n\nThis cannot be undone.";

    public void SaveBatch() => Async.Run(async () =>
    {
        Confirming.Value = false;
        var fields = Lib.BatchFields(Batch.Peek!, Draft()).Fields;
        var songs = Chosen.Peek;
        var failures = new List<string>();
        for (var index = 0; index < songs.Count; index++)
        {
            Progress.Value = $"Applying {index + 1} of {songs.Count}…";
            try
            {
                var sent = new List<KV> { Pair("id", songs[index].Text("id")) };
                sent.AddRange(fields);
                Replace(new JsonView(await Fleet.Act<JsonElement>(_name, "edit-song", sent)));
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
            {
                failures.Add($"{First(songs[index], "titles")}: {exception.Message}");
            }
        }

        Progress.Value = "";
        Batch.Value = null;
        Note.Value = failures.Count > 0
            ? ($"{songs.Count - failures.Count} of {songs.Count} saved.\n{string.Join('\n', failures.Take(10))}", true)
            : ($"{songs.Count} saved.", false);
    });

    public void RefreshCovers() => Async.Run(async () =>
    {
        var songs = Chosen.Peek;
        var failures = new List<string>();
        for (var index = 0; index < songs.Count; index++)
        {
            Progress.Value = $"Reading {index + 1} of {songs.Count}…";
            try
            {
                await Fleet.Act<JsonElement>(_name, "refresh-cover", [Pair("id", songs[index].Text("id"))]);
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
            {
                failures.Add($"{First(songs[index], "titles")}: {exception.Message}");
            }
        }

        Progress.Value = "";
        Note.Value = ($"{songs.Count - failures.Count} of {songs.Count} cover(s) re-read.{(failures.Count > 0 ? "\n" + string.Join('\n', failures.Take(10)) : "")}", failures.Count > 0);
    });
}
