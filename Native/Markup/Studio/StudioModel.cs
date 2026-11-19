using System.Text.Json;
using System.Text.RegularExpressions;
using Musicrain.Audio;
using Musicrain.Core;
using Musicrain.Logic;
using Musicrain.Stores;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Sundex.Components.Inputs;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Markup;

/// <summary>
///     components/studio/Studio.svelte's script: the lyrics service, the texts, generating and
///     saving the LRC, hearing a stem in the song's place, and restamping lines. Studio.snx.xml binds
///     to it. Made inside the page's scope; everything it starts ends with the page.
/// </summary>
public sealed partial class StudioModel
{
    public sealed record Ear(string Kind, string Label, string Role);

    public static readonly Ear[] Ears =
    [
        new("song", "Song", "The song as listeners hear it."),
        new("lead", "Lead vocal", "The singer out front, without backing voices or duet partners."),
        new("vocals", "All voices", "Every voice, without the instruments.")
    ];

    private string _loadedFor = "";
    private string _untouched = "";
    private double _level;
    private TextInput? _editor;

    public StudioModel()
    {
        var scope = Scope.Current!;
        Track = Computed(() => Current.Id.Value.StartsWith("audio://") ? Current.Id.Value : "");
        Draft = Computed(() => Lrc.Value.Trim() != "" ? DraftOf(Lrc.Value) : null);
        Now = Computed(() =>
        {
            var at = AudioState.CurrentSeconds.Value;
            return Draft.Value?.Lines.LastOrDefault(line => line.At != null && line.At <= at);
        });
        Language = Computed(() =>
        {
            var first = Knobs.Value.FirstOrDefault();
            if (first == null || !Settings.Value.TryGetValue(first.Text("name") ?? "", out var value)) return "";
            return first.Items("choices").FirstOrDefault(choice => choice.Element.GetProperty("value").GetRawText() == value.GetRawText())?.Text("label") ?? "";
        });
        Turned = Computed(() => Knobs.Value.Count(knob =>
            Settings.Value.TryGetValue(knob.Text("name") ?? "", out var value) && value.GetRawText() != knob.Element.GetProperty("default").GetRawText()));
        Role = Computed(() => Stems.Value.Count > 0
            ? Ears.First(option => option.Kind == Hearing.Value).Role
            : "Stems arrive with Regenerate, which separates the ones its settings use.");
        LineStamps = Computed(() => Lrc.Value.Split('\n').Select(line => StampPattern().Matches(line).Select(Seconds).ToList()).ToList());
        NowLine = Computed(() => Now.Value?.At is { } at ? LineStamps.Value.FindIndex(stamps => stamps.Contains(at)) : -1);
        FlaggedLines = Computed(() =>
        {
            var lines = new List<int>();
            for (var index = 0; index < LineStamps.Value.Count; index++)
                if (LineStamps.Value[index].Any(at => Flagged.Value.Any(line => Math.Abs(line.Number("start") - at) < 0.006)))
                    lines.Add(index);
            return lines;
        });

        // How long the current wait or stage has run: a minute of separating reads as work, not as a hang.
        Effect(() =>
        {
            if (Busy.Value == "") return;
            var since = Frame.Now;
            Untrack(() => Waited.Value = 0);
            var tick = Frame.Every(1000, () => Waited.Value = (int)((Frame.Now - since) / 1000));
            OnCleanup(tick.Dispose);
        });

        // The gate has already turned away a 401 or a 403, so a failure here is the pod itself.
        Async.Run(async () =>
        {
            try
            {
                var answer = await Call<JsonElement>("/knobs");
                Knobs.Value = answer.EnumerateArray().Select(knob => new JsonView(knob.Clone())).ToList();
                Settings.Value = Defaults();
                Server.Value = "up";
            }
            catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
            {
                Server.Value = "down";
            }
        });

        // The playing track is the one being worked on; a new one loads its texts once.
        Effect(() =>
        {
            var id = Track.Value;
            if (Server.Value == "up" && id != "" && id != _loadedFor) Untrack(() => Async.Run(() => LoadTexts(id)));
        });

        // Every edit of the LRC is the draft the pane shows, a beat after typing stops.
        Effect(() =>
        {
            var lines = Draft.Value;
            var id = Track.Value;
            if (id == "") return;
            var timer = Frame.After(150, () =>
            {
                LyricsState.ShowDraft(id, lines);
                if (lines != null) LyricsState.Open = true;
            });
            OnCleanup(timer.Dispose);
        });

        // Whatever plays by now, even a track with no file: the draft must not outlive the studio.
        scope.OnDispose(() => LyricsState.ShowDraft(Track.Peek, null));

        // A stem belongs to one track: the next one, and leaving the page, go back to the song.
        Effect(() =>
        {
            _ = Track.Value;
            OnCleanup(() => Untrack(() => Hear("song")));
        });

        // The player stays silent while a stem plays in its place; its volume slider sets the stem's.
        Effect(() =>
        {
            if (Hearing.Value == "song") return;
            if (AudioState.Volume.Value > 0)
            {
                _level = AudioState.Volume.Value;
                Untrack(() => AudioState.Volume.Value = 0);
            }

            Stem.Volume = _level;
        });

        // The stem follows the player's clock: its play, its pause, and a seek within a quarter second.
        Effect(() =>
        {
            if (Hearing.Value == "song" || AudioState.Paused.Value)
            {
                Stem.Pause();
                return;
            }

            double At() => Untrack(() => AudioState.PositionNow());
            Stem.Seek(At());
            Stem.Play();
            var settled = Frame.Now + 1000;
            var timer = Frame.Every(250, () =>
            {
                if (Frame.Now < settled) return;
                if (Math.Abs(Stem.Position - At()) <= 0.25) return;
                Stem.Seek(At());
                settled = Frame.Now + 1000;
            });
            OnCleanup(timer.Dispose);
        });
    }

    // ── State ────────────────────────────────────────────────────────────────────────────────

    public State<string> Server { get; } = State("checking");
    public State<string> Query { get; } = State("");
    public State<List<SearchResult>> Results { get; } = State(new List<SearchResult>());
    public State<List<JsonView>> Candidates { get; } = State(new List<JsonView>());
    public State<string> Chosen { get; } = State("0");
    public State<string> Source { get; } = State("");
    public State<string> Lrc { get; } = State("");
    public State<List<JsonView>> Flagged { get; } = State(new List<JsonView>());
    public State<string> Busy { get; } = State("");
    public State<List<(string Label, int Took)>> Steps { get; } = State(new List<(string Label, int Took)>());
    public State<string> Note { get; } = State("");
    public State<string> Link { get; } = State("");

    /// <summary>Which sheet a narrow window shows: "source" or "lrc".</summary>
    public State<string> Pane { get; } = State("source");

    public State<List<JsonView>> Knobs { get; } = State(new List<JsonView>());
    public State<Dictionary<string, JsonElement>> Settings { get; } = State(new Dictionary<string, JsonElement>());
    public State<List<string>> Stems { get; } = State(new List<string>());

    /// <summary>What plays: "song", or the stem in its place.</summary>
    public State<string> Hearing { get; } = State("song");

    /// <summary>The stem being fetched, if one is.</summary>
    public State<string?> Loading { get; } = State<string?>(null);

    public State<int> Waited { get; } = State(0);

    public Computed<string> Track { get; }
    public Computed<Lyrics?> Draft { get; }
    public Computed<LyricLine?> Now { get; }
    public Computed<string> Language { get; }
    public Computed<int> Turned { get; }
    public Computed<string> Role { get; }

    // For the LRC box's decoration only: none of it writes to the text or the logic above.
    public Computed<List<List<double>>> LineStamps { get; }
    public Computed<int> NowLine { get; }
    public Computed<List<int>> FlaggedLines { get; }

    public IReadOnlyList<(string Value, string Label)> CandidateOptions =>
        Candidates.Value.Select((candidate, index) => (index.ToString(), candidate.Text("label") ?? "")).ToList();

    // ── LRC text ─────────────────────────────────────────────────────────────────────────────

    private static string Lirika => $"{Api.Base}/Lirika";

    [GeneratedRegex(@"\[(?:(\d+):)?(\d{1,2}):(\d{1,2})(?:[.:](\d{1,3}))?\]")]
    private static partial Regex StampPattern();

    [GeneratedRegex(@"^\[#:edited:[^\]]*\]$", RegexOptions.Multiline)]
    private static partial Regex EditedTag();

    private static double Seconds(Match match)
    {
        var fraction = match.Groups[4].Value;
        var part = fraction != "" ? int.Parse(fraction) / Math.Pow(10, fraction.Length) : 0;
        var hours = match.Groups[1].Success ? int.Parse(match.Groups[1].Value) : 0;
        return hours * 3600 + int.Parse(match.Groups[2].Value) * 60 + int.Parse(match.Groups[3].Value) + part;
    }

    /// <summary>The LRC, read the way stih's LrcParser reads it.</summary>
    public static Lyrics DraftOf(string text)
    {
        var timed = new List<(double At, string Text, int Order)>();
        foreach (var raw in text.Split('\n'))
        {
            var stamps = StampPattern().Matches(raw);
            if (stamps.Count == 0) continue;
            var last = stamps[^1];
            var words = raw[(last.Index + last.Length)..].Trim();
            foreach (Match stamp in stamps) timed.Add((Seconds(stamp), words, timed.Count));
        }

        var lines = timed.OrderBy(entry => entry.At).ThenBy(entry => entry.Order).Select(entry => new LyricLine(entry.At, entry.Text)).ToList();
        return new Lyrics("Synchronized", "Generated", lines, string.Join('\n', lines.Select(line => line.Text)).Trim(), null);
    }

    public static string Stamp(double at)
    {
        var hundredths = (int)Math.Max(0, Math.Round(at * 100));
        var minutes = hundredths / 6000;
        var rest = hundredths % 6000;
        return $"[{minutes:00}:{rest / 100:00}.{rest % 100:00}]";
    }

    public static string Elapsed(int seconds) => $"{seconds / 60}:{seconds % 60:00}";

    private Dictionary<string, JsonElement> Defaults() =>
        Knobs.Peek.ToDictionary(knob => knob.Text("name") ?? "", knob => knob.Element.GetProperty("default").Clone());

    public void ResetSettings() => Settings.Value = Defaults();

    private static Task<T?> Call<T>(string path, object? body = null) =>
        Staff.Call<T>($"{Lirika}{path}", body == null ? null : HttpMethod.Post, body);

    // ── Loading ──────────────────────────────────────────────────────────────────────────────

    private async Task LoadStems(string id)
    {
        try
        {
            var answer = await Call<JsonElement>($"/stems?id={Url.Escape(id)}");
            Stems.Value = new JsonView(answer).Strings("stems");
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            Stems.Value = [];
        }
    }

    private async Task LoadTexts(string id)
    {
        _loadedFor = id;
        Lrc.Value = "";
        Settings.Value = Defaults();
        Steps.Value = [];
        Busy.Value = "Looking for the words…";
        Note.Value = "";
        Async.Run(() => LoadStems(id));
        try
        {
            var found = new JsonView(await Call<JsonElement>($"/text?id={Url.Escape(id)}"));
            var list = found.Items("candidates");
            Candidates.Value = list;
            Chosen.Value = "0";
            Source.Value = list.FirstOrDefault()?.Text("text") ?? "";
            Lrc.Value = found.Text("saved") ?? "";
            _untouched = Lrc.Peek;
            Flagged.Value = [];
            Pane.Value = Lrc.Peek != "" ? "lrc" : "source";
            if (list.Count == 0) Note.Value = "No text anywhere: paste the words into the source box.";
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            Note.Value = exception.Message;
        }
        finally
        {
            Busy.Value = "";
        }
    }

    public void Choose(string value)
    {
        Chosen.Value = value;
        if (int.TryParse(value, out var at) && at < Candidates.Peek.Count) Source.Value = Candidates.Peek[at].Text("text") ?? Source.Peek;
    }

    // ── Ears ─────────────────────────────────────────────────────────────────────────────────

    public void Hear(string kind) => Async.Run(async () =>
    {
        if (kind == Hearing.Peek) return;
        if (kind == "song")
        {
            AudioState.Volume.Value = _level;
            Hearing.Value = "song";
            Stem.Clear();
            return;
        }

        var id = Track.Peek;
        Loading.Value = kind;
        Note.Value = "";
        try
        {
            using var response = await Staff.Raw($"{Lirika}/stem?id={Url.Escape(id)}&kind={kind}");
            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (id != Track.Peek) return;
            await Stem.Load(bytes);
            Hearing.Value = kind;
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or IOException)
        {
            Note.Value = exception.Message;
        }
        finally
        {
            Loading.Value = null;
        }
    });

    public bool EarDisabled(Ear option) => option.Kind != "song" && (!Stems.Value.Contains(option.Kind) || Loading.Value != null);

    // ── Search, link, generate, save ─────────────────────────────────────────────────────────

    public void FetchLink() => Async.Run(async () =>
    {
        if (Link.Peek.Trim() == "") return;
        Busy.Value = "Fetching the page…";
        Note.Value = "";
        try
        {
            var found = new JsonView(await Call<JsonElement>($"/link?url={Url.Escape(Link.Peek.Trim())}"));
            Candidates.Value = [.. Candidates.Peek, found];
            Chosen.Value = (Candidates.Peek.Count - 1).ToString();
            Source.Value = found.Text("text") ?? "";
            Link.Value = "";
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            Note.Value = exception.Message;
        }
        finally
        {
            Busy.Value = "";
        }
    });

    public void Search() => Async.Run(async () =>
    {
        if (Query.Peek.Trim() == "") return;
        Busy.Value = "Searching…";
        try
        {
            Results.Value = (await Songs.SearchAll(Query.Peek)).Where(result => result.Id.StartsWith("audio://")).ToList();
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            Note.Value = exception.Message;
        }
        finally
        {
            Busy.Value = "";
        }
    });

    public void Pick(SearchResult result)
    {
        Queue.PlayNow(result);
        Results.Value = [];
    }

    public void Regenerate() => Async.Run(async () =>
    {
        if (Track.Peek == "" || Source.Peek.Trim() == "") return;
        var id = Track.Peek;
        const string asking = "Asking the lyrics service…";
        Busy.Value = asking;
        Steps.Value = [];
        Note.Value = "";
        var finished = false;
        try
        {
            using var response = await Staff.Raw($"{Lirika}/generate", HttpMethod.Post,
                new { id, text = Source.Peek, settings = Settings.Peek }, HttpCompletionOption.ResponseHeadersRead);
            await using var body = await response.Content.ReadAsStreamAsync();
            await foreach (var element in Api.StreamJson<JsonElement>(body))
            {
                if (id != Track.Peek) return;
                var evt = new JsonView(element);
                if (evt.Text("stage") is { } stage)
                {
                    if (Busy.Peek != asking) Steps.Value = [.. Steps.Peek, (Busy.Peek, Waited.Peek)];
                    Busy.Value = stage;
                }
                else if (evt.Child("error") is { } error)
                {
                    throw new IOException($"{Busy.Peek}: {error.Text("message")}");
                }
                else if (evt.Child("result") is { } result)
                {
                    finished = true;
                    Lrc.Value = result.Text("lrc") ?? "";
                    _untouched = Lrc.Peek;
                    Flagged.Value = result.Items("lines").Where(line => line.Items("flags").Count > 0).ToList();
                    Note.Value = string.Join("; ", result.Strings("songFlags"));
                    Pane.Value = "lrc";
                    Async.Run(() => LoadStems(id));
                }
            }

            if (!finished) throw new IOException($"{Busy.Peek}: the lyrics service stopped answering.");
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or IOException or JsonException)
        {
            if (id == Track.Peek) Note.Value = exception.Message;
        }
        finally
        {
            if (id == Track.Peek)
            {
                Busy.Value = "";
                Steps.Value = [];
            }
        }
    });

    private static string MarkedEdited(string text) =>
        EditedTag().IsMatch(text) ? EditedTag().Replace(text, "[#:edited:yes]") : $"[#:edited:yes]\n{text}";

    public void Save() => Async.Run(async () =>
    {
        if (Track.Peek == "") return;
        try
        {
            if (Lrc.Peek != _untouched) Lrc.Value = MarkedEdited(Lrc.Peek);
            var saved = new JsonView(await Call<JsonElement>("/save", new { id = Track.Peek, lrc = Lrc.Peek, text = Source.Peek }));
            _untouched = Lrc.Peek;
            Note.Value = $"Saved to {saved.Text("lrc")}";
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or JsonException)
        {
            Note.Value = exception.Message;
        }
    });

    // ── Knobs ────────────────────────────────────────────────────────────────────────────────

    public bool KnobOff(JsonView knob) =>
        knob.Strings("needs").Any(need => Settings.Value.TryGetValue(need, out var value) && value.ValueKind == JsonValueKind.False);

    public string KnobValue(JsonView knob) => Settings.Value.TryGetValue(knob.Text("name") ?? "", out var value) ? JsonView.Scalar(value) : "";

    public string KnobRaw(JsonView knob) => Settings.Value.TryGetValue(knob.Text("name") ?? "", out var value) ? value.GetRawText() : "";

    public double KnobNumber(JsonView knob) =>
        Settings.Value.TryGetValue(knob.Text("name") ?? "", out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : knob.Number("min");

    public static IReadOnlyList<(string Value, string Label)> KnobChoices(JsonView knob) =>
        knob.Items("choices").Select(choice => (choice.Element.GetProperty("value").GetRawText(), choice.Text("label") ?? "")).ToList();

    public void SetKnob(JsonView knob, string raw) =>
        Settings.Value = new Dictionary<string, JsonElement>(Settings.Peek) { [knob.Text("name") ?? ""] = JsonDocument.Parse(raw).RootElement.Clone() };

    public void SetKnobNumber(JsonView knob, double value)
    {
        var step = knob.Number("step");
        var min = knob.Number("min");
        if (step > 0) value = min + Math.Round((value - min) / step) * step;
        SetKnob(knob, Math.Round(value, 6).ToString(System.Globalization.CultureInfo.InvariantCulture));
    }

    // ── Restamping ───────────────────────────────────────────────────────────────────────────

    /// <summary>The LRC box: restamping reads its caret, and its keys come here first.</summary>
    public void Attach(TextInput editor)
    {
        _editor = editor;
        editor.OnKey = EditorKey;
    }

    private void Restamp(Func<double, double> to)
    {
        if (_editor is not { } editor) return;
        var caret = editor.CaretIndex;
        var text = Lrc.Peek;
        var start = caret > 0 ? text.LastIndexOf('\n', caret - 1) + 1 : 0;
        var newline = text.IndexOf('\n', caret);
        var end = newline == -1 ? text.Length : newline;
        var line = text[start..end];
        var found = StampPattern().Match(line);
        var at = found.Success ? Seconds(found) : AudioState.PositionNow();
        var words = found.Success ? line[(found.Index + found.Length)..] : line;
        Lrc.Value = text[..start] + Stamp(to(at)) + words + text[end..];
        var position = start + Stamp(0).Length;
        // A timing button leaves the focus in the LRC box.
        Frame.Post(() =>
        {
            editor.MoveCaret(position);
            editor.Context.Focus(editor);
        });
    }

    public void AtPlayhead() => Restamp(_ => AudioState.PositionNow());
    public void Nudge(double by) => Restamp(at => at + by);

    private bool EditorKey(KeyboardKeyEventArgs args)
    {
        // Ctrl+Enter, as the port had it: Game.FullscreenShortcut now lets an app keep Alt+Enter,
        // but Alt+↑↓ are the nudges and Ctrl+Enter reads as "commit this line".
        if (args.Control && args.Key == Keys.Enter)
        {
            AtPlayhead();
            return true;
        }

        if (!args.Alt) return false;
        switch (args.Key)
        {
            case Keys.Up:
                Nudge(-0.1);
                return true;
            case Keys.Down:
                Nudge(0.1);
                return true;
            default:
                return false;
        }
    }

    public void PlayNowLine()
    {
        if (Now.Peek?.At is { } at) PlayerState.Seek(at);
    }
}
