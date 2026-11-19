using System.Text.Json;
using Musicrain.Core;
using Musicrain.Logic;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Stores;

/// <summary>state/history.svelte.ts: what is playing, how much was heard, and the outbox of unconfirmed plays.</summary>
public static class ListenHistory
{
    private const string OutboxKey = "musicrain.history-outbox";
    private const string SessionKey = "musicrain.history-session";
    private const double SessionGapMs = 30 * 60_000;
    private const double CountsMs = 30_000;
    private const int OutboxLimit = 200;
    private const double OutboxHorizonMs = 30 * 86_400_000d;

    public static readonly State<bool> Paused = State(false);

    private static Open? _play;
    private static double _last;
    private static Task? _flushing;
    private static bool _again;

    private static readonly Dictionary<string, string> EndedBy = new()
    {
        ["chosen"] = "replaced",
        ["collection"] = "replaced",
        ["autoplay"] = "replaced",
        ["next"] = "skipped",
        ["previous"] = "previous",
        ["room"] = "skipped"
    };

    private sealed class Open
    {
        public string Id = "";
        public PlayBody Body = new();
        public string? Account;
        public double Heard;
        public bool Counted;
    }

    public sealed record Entry(PlayBody Body, string? Account);

    private sealed record SessionState(string Id, int Position, double LastMs);

    private static string? Owner() => Account.Username.Peek?.ToLowerInvariant();

    public static void Init()
    {
        Effect(() =>
        {
            var seconds = AudioState.CurrentSeconds.Value;
            Untrack(() => Tick(seconds));
        });
        Effect(() =>
        {
            var token = Account.Token.Value;
            Untrack(() =>
            {
                if (token != null)
                    Async.Run(async () =>
                    {
                        try
                        {
                            await HistoryApi.Claim(token);
                        }
                        catch (Exception exception) when (exception is not OperationCanceledException)
                        {
                            App.Log.Debug("[History] Claim failed: {Message}", exception.Message);
                        }
                    });
                Flush();
            });
        });
    }

    public static void Begin(SearchResult track, string reason, bool shuffled = false)
    {
        if (_play != null) End(EndedBy[reason]);
        _last = 0;
        if (Paused.Peek) return;

        var now = DateTimeOffset.Now;
        var origin = reason == "room" ? new Origin("room") : track.Origin;
        var durationMs = (long)Math.Round(Lib.SpanSeconds(track.Duration) * 1000);
        var session = NextSession(now.ToUnixTimeMilliseconds());

        _play = new Open
        {
            Id = Guid.NewGuid().ToString(),
            Account = Owner(),
            Body = new PlayBody
            {
                TrackId = track.Id,
                StartedUtc = now.UtcDateTime.ToString("O"),
                UtcOffsetMinutes = (int)now.Offset.TotalMinutes,
                DurationMs = Math.Max(durationMs, 0),
                StartReason = reason,
                SourceKind = origin?.Kind ?? "queue",
                SourceId = origin?.Id,
                SessionId = session.Id,
                SessionPosition = session.Position,
                Shuffled = shuffled
            }
        };
        Send(_play);
    }

    public static void End(string reason)
    {
        var play = _play;
        if (play == null) return;
        _play = null;
        play.Body.EndReason = reason;
        Send(play);
    }

    private static void Tick(double seconds)
    {
        var gap = seconds - _last;
        _last = seconds;
        var play = _play;
        if (play == null || gap <= 0 || gap >= 3) return;
        play.Heard += gap;
        if (play.Counted || play.Heard * 1000 < CountsMs) return;
        play.Counted = true;
        Send(play);
    }

    public static Task Flush()
    {
        if (_flushing != null)
        {
            _again = true;
            return _flushing;
        }

        _flushing = Run();
        return _flushing;

        static async Task Run()
        {
            try
            {
                do
                {
                    _again = false;
                    await Drain();
                } while (_again);
            }
            finally
            {
                _flushing = null;
            }
        }
    }

    private static Dictionary<string, Entry> Read() => Storage.GetJson<Dictionary<string, Entry>>(OutboxKey) ?? [];

    private static Dictionary<string, Entry> Prune(Dictionary<string, Entry> outbox, string? signedIn)
    {
        var now = DateTimeOffset.UtcNow;
        return outbox
            .Where(pair => pair.Value.Account == null || pair.Value.Account == signedIn)
            .Where(pair => DateTimeOffset.TryParse(pair.Value.Body.StartedUtc, out var at) && (now - at).TotalMilliseconds < OutboxHorizonMs)
            .OrderBy(pair => pair.Value.Body.StartedUtc, StringComparer.Ordinal)
            .TakeLast(OutboxLimit)
            .ToDictionary(pair => pair.Key, pair => pair.Value);
    }

    private static async Task Drain()
    {
        var outbox = Prune(Read(), Owner());
        Storage.SetJson(OutboxKey, outbox);

        foreach (var (id, entry) in outbox)
        {
            var status = await HistoryApi.PutPlay(id, entry.Body, Account.Token.Peek);
            if (status is 0 or 429 or >= 500) return;
            if (status == 401)
            {
                Account.Reject(401);
                return;
            }

            var now = Read();
            if (now.TryGetValue(id, out var current) &&
                JsonSerializer.Serialize(current.Body) == JsonSerializer.Serialize(entry.Body))
            {
                now.Remove(id);
                Storage.SetJson(OutboxKey, now);
            }
        }
    }

    private static void Send(Open play)
    {
        play.Body.PlayedMs = (long)Math.Round(play.Heard * 1000);
        var outbox = Read();
        outbox[play.Id] = new Entry(play.Body.Clone(), play.Account);
        Storage.SetJson(OutboxKey, outbox);
        var stored = Storage.GetJson<SessionState>(SessionKey);
        if (stored != null) Storage.SetJson(SessionKey, stored with { LastMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() });
        Flush();
    }

    private static SessionState NextSession(double now)
    {
        var stored = Storage.GetJson<SessionState>(SessionKey);
        var session = stored != null && now - stored.LastMs <= SessionGapMs
            ? stored with { Position = stored.Position + 1, LastMs = now }
            : new SessionState(Guid.NewGuid().ToString(), 0, now);
        Storage.SetJson(SessionKey, session);
        return session;
    }
}

/// <summary>state/lyrics.svelte.ts. No morphs here, so <c>shift</c> has nothing to hand in.</summary>
public static class LyricsState
{
    public static readonly State<string> Status = State("idle");
    public static readonly State<Lyrics?> Words = State<Lyrics?>(null);
    public static readonly State<int> ActiveIndex = State(-1);
    private static readonly State<bool> OpenSignal = State(false);
    private static readonly State<bool> Wordless = State(false);
    private static int _generation;
    private static CancellationTokenSource? _inFlight;
    private static string _loadedId = "";
    private static (string Id, Lyrics Lyrics)? _draft;

    public static bool Open
    {
        get => OpenSignal.Value;
        set
        {
            OpenSignal.Value = value;
            if (value)
            {
                Wordless.Value = false;
                Load();
            }
            else
            {
                Cancel();
            }
        }
    }

    public static bool Shown => OpenSignal.Value && !Wordless.Value;

    public static void Load()
    {
        var id = Current.Id.Peek;
        if (id == "")
        {
            Cancel();
            Words.Value = null;
            ActiveIndex.Value = -1;
            Status.Value = "idle";
            _loadedId = "";
            return;
        }

        if (!OpenSignal.Peek) return;
        if (_draft?.Id == id)
        {
            Cancel();
            _loadedId = id;
            Words.Value = _draft.Value.Lyrics;
            Status.Value = "ready";
            Wordless.Value = false;
            return;
        }

        if (_loadedId == id && Status.Peek != "error") return;

        Cancel();
        var generation = ++_generation;
        var controller = new CancellationTokenSource();
        _inFlight = controller;
        Status.Value = "loading";
        Words.Value = null;
        ActiveIndex.Value = -1;

        Async.Run(async () =>
        {
            try
            {
                var found = await Songs.GetLyrics(id, controller.Token);
                if (generation != _generation) return;
                _loadedId = id;
                Words.Value = found;
                Status.Value = found != null ? "ready" : "none";
                Wordless.Value = found == null;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception)
            {
                if (generation != _generation) return;
                _loadedId = "";
                Words.Value = null;
                Status.Value = "error";
                Wordless.Value = false;
            }
        });
    }

    public static void ShowDraft(string id, Lyrics? draft)
    {
        _draft = draft != null ? (id, draft) : null;
        _loadedId = "";
        Load();
    }

    private static void Cancel()
    {
        _generation++;
        _inFlight?.Cancel();
        _inFlight = null;
    }
}

/// <summary>state/settings.svelte.ts: every preference, mirrored on this device and merged with the account's.</summary>
public static class Settings
{
    private const string StorageKey = "musicrain.settings";
    private const double PushDelayMs = 1000;

    private sealed record QualityValue(string Codec, int Bitrate);

    private sealed class Field(Func<object?> get, Action<JsonElement> set, Func<JsonElement, bool> valid, string sync)
    {
        public Func<object?> Get { get; } = get;
        public Action<JsonElement> Set { get; } = set;
        public Func<JsonElement, bool> Valid { get; } = valid;
        public string Sync { get; } = sync;
    }

    private static readonly Dictionary<string, Field> Fields = new()
    {
        ["quality"] = new Field(
            () => new QualityValue(Quality.Codec.Value, Quality.Bitrate.Value),
            value =>
            {
                Quality.Codec.Value = value.GetProperty("codec").GetString()!;
                Quality.Bitrate.Value = value.GetProperty("bitrate").GetInt32();
            },
            value => value.ValueKind == JsonValueKind.Object &&
                     value.TryGetProperty("codec", out var codec) && Quality.Codecs.Contains(codec.GetString()) &&
                     value.TryGetProperty("bitrate", out var bitrate) && bitrate.TryGetInt32(out var kbps) && Quality.Bitrates.Contains(kbps),
            "optional"),
        ["chatName"] = new Field(
            () => User.Username.Value,
            value => User.Username.Value = value.ValueKind == JsonValueKind.Null ? null : value.GetString(),
            value => value.ValueKind == JsonValueKind.Null || value is { ValueKind: JsonValueKind.String } && value.GetString()!.Length <= 60,
            "optional"),
        ["lyricsOpen"] = new Field(() => LyricsState.Open, value => LyricsState.Open = value.GetBoolean(), IsBool, "always"),
        ["historyPaused"] = new Field(() => ListenHistory.Paused.Value, value => ListenHistory.Paused.Value = value.GetBoolean(), IsBool, "always"),
        ["trackTools"] = new Field(() => Advanced.TrackTools.Value, value => Advanced.TrackTools.Value = value.GetBoolean(), IsBool, "always"),
        ["vibrationMs"] = new Field(() => Advanced.VibrationMs.Value, value => Advanced.VibrationMs.Value = value.GetInt32(),
            value => value.TryGetInt32(out var milliseconds) && Advanced.Vibrations.Any(vibration => vibration.Milliseconds == milliseconds), "never"),
        ["logSync"] = new Field(() => Advanced.LogSync.Value, value =>
        {
            Advanced.LogSync.Value = value.GetBoolean();
            SyncClock.Debug = Advanced.LogSync.Peek;
        }, IsBool, "never")
    };

    private static bool IsBool(JsonElement value) => value.ValueKind is JsonValueKind.True or JsonValueKind.False;

    public static readonly State<List<string>> DeviceOnly = State(new List<string>());

    private static readonly HashSet<string> DirtyKeys = [];
    private static readonly Dictionary<string, string> Known = [];
    private static bool _signedIn;
    private static IDisposable? _timer;
    private static bool _loaded;

    private sealed record Stored(Dictionary<string, JsonElement>? Values, List<string>? DeviceOnly, List<string>? Dirty);

    public static bool IsDeviceOnly(string key) => Fields[key].Sync == "never" || DeviceOnly.Value.Contains(key);
    public static string SyncOf(string key) => Fields[key].Sync;

    private static string Json_(object? value) => JsonSerializer.Serialize(value, Json.Options);

    public static void Load()
    {
        if (_loaded) return;
        _loaded = true;

        var stored = Storage.GetJson<Stored>(StorageKey);
        DeviceOnly.Value = (stored?.DeviceOnly ?? []).Where(fieldKey => Fields.TryGetValue(fieldKey, out var field) && field.Sync == "optional").ToList();
        foreach (var key in stored?.Dirty ?? []) if (Fields.ContainsKey(key)) DirtyKeys.Add(key);

        foreach (var (key, field) in Fields)
        {
            if (stored?.Values != null && stored.Values.TryGetValue(key, out var value) && field.Valid(value)) field.Set(value);
            Known[key] = Json_(Untrack(field.Get));
        }

        Effect(() =>
        {
            var values = Fields.ToDictionary(pair => pair.Key, pair => Json_(pair.Value.Get()));
            Untrack(() => Follow(values));
        });
        Effect(() =>
        {
            var signedIn = Account.Token.Value != null;
            Untrack(() => OnAccount(signedIn));
        });
    }

    public static void SetDeviceOnly(string key, bool on)
    {
        if (Fields[key].Sync != "optional" || on == Untrack(() => IsDeviceOnly(key))) return;
        if (on)
        {
            DeviceOnly.Value = [.. DeviceOnly.Peek, key];
            DirtyKeys.Remove(key);
            Save();
            return;
        }

        DeviceOnly.Value = DeviceOnly.Peek.Where(other => other != key).ToList();
        Save();
        Async.Run(Pull);
    }

    private static void Follow(Dictionary<string, string> values)
    {
        var changed = false;
        foreach (var (key, now) in values)
        {
            if (Known.GetValueOrDefault(key) == now) continue;
            Known[key] = now;
            if (Account.Token.Peek != null && !IsDeviceOnly(key)) DirtyKeys.Add(key);
            changed = true;
        }

        if (!changed) return;
        Save();
        Schedule();
    }

    private static void OnAccount(bool signedIn)
    {
        if (signedIn && !_signedIn) Async.Run(Pull);
        if (!signedIn && DirtyKeys.Count > 0)
        {
            DirtyKeys.Clear();
            Save();
        }

        _signedIn = signedIn;
    }

    private static async Task Pull()
    {
        if (Account.Token.Peek is not { } token) return;
        Dictionary<string, JsonElement>? saved;
        try
        {
            saved = (await Accounts.GetSettings(token)).Settings;
        }
        catch (Exception exception)
        {
            Failed(exception);
            return;
        }

        if (Account.Token.Peek != token) return;
        var remote = saved ?? [];
        foreach (var (key, field) in Fields)
        {
            if (IsDeviceOnly(key) || DirtyKeys.Contains(key)) continue;
            if (remote.TryGetValue(key, out var value))
            {
                if (field.Valid(value)) Apply(key, value);
                continue;
            }

            if (key == "chatName" && Account.Username.Peek != null)
                Apply(key, JsonSerializer.SerializeToElement(Account.Username.Peek));

            if (Known.GetValueOrDefault(key) is not (null or "null")) DirtyKeys.Add(key);
        }

        Save();
        await Push();
    }

    private static void Apply(string key, JsonElement value)
    {
        Fields[key].Set(value);
        Known[key] = Json_(Untrack(Fields[key].Get));
    }

    private static List<string> Pending() => DirtyKeys.Where(key => !Untrack(() => IsDeviceOnly(key))).ToList();

    private static void Schedule()
    {
        _timer?.Dispose();
        if (Account.Token.Peek != null && Pending().Count > 0)
            _timer = Frame.After(PushDelayMs, () => Async.Run(Push));
    }

    private static async Task Push()
    {
        _timer?.Dispose();
        if (Account.Token.Peek is not { } token) return;
        var pending = Pending();
        if (pending.Count == 0) return;
        var sent = pending.Select(key => (key, Known[key])).ToList();
        try
        {
            await Accounts.PatchSettings(token, sent.ToDictionary(entry => entry.key, entry => JsonSerializer.Deserialize<JsonElement>(entry.Item2)));
        }
        catch (Exception exception)
        {
            Failed(exception);
            return;
        }

        foreach (var (key, value) in sent)
            if (Known[key] == value)
                DirtyKeys.Remove(key);
        Save();
    }

    private static void Failed(Exception error)
    {
        if (error is AudioApiError api) Account.Reject(api.Status);
    }

    private static void Save()
    {
        var values = Known.ToDictionary(pair => pair.Key, pair => JsonSerializer.Deserialize<JsonElement>(pair.Value));
        Storage.SetJson(StorageKey, new Stored(values, DeviceOnly.Peek, [.. DirtyKeys]));
    }
}
