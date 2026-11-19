using Musicrain.Core;
using Musicrain.Logic;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Stores;

/// <summary>state/audio.svelte.ts. The engine in Audio/Player.cs reads the intent and writes the position.</summary>
public static class AudioState
{
    private const string LatencyKey = "musicrain.latency-ms";
    private const int LatencyLimitMs = 1000;

    public static readonly State<double> Volume = State(0.2);
    public static readonly State<double> CurrentSeconds = State(0d);
    public static readonly State<double> BufferedSeconds = State(0d);
    public static readonly State<bool> Paused = State(true);
    public static readonly State<double> Rate = State(1d);
    public static readonly State<bool?> Blocked = State<bool?>(null);
    public static readonly State<int> MeasuredMs = State(0);
    public static readonly State<int> LatencyMsSignal = State(Clamp(int.TryParse(Storage.Get(LatencyKey), out var value) ? value : 0));

    public static Func<double> PositionNow = () => CurrentSeconds.Peek;
    public static Action Unblock = () => { };

    private static int Clamp(int value) => Math.Clamp(value, -LatencyLimitMs, LatencyLimitMs);

    public static int LatencyMs
    {
        get => LatencyMsSignal.Value;
        set
        {
            LatencyMsSignal.Value = Clamp(value);
            Storage.Set(LatencyKey, LatencyMsSignal.Peek.ToString());
        }
    }
}

public static class Quality
{
    public static readonly string[] Codecs = ["Opus", "Vorbis", "FLAC", "MP3", "AAC"];
    public static readonly int[] Bitrates = [32, 64, 96, 112, 128, 144, 160, 192, 256, 320];
    public static readonly State<int> Bitrate = State(192);
    public static readonly State<string> Codec = State("Opus");
}

public static class Current
{
    public static readonly State<string> Id = State("");
    public static readonly State<string> Name = State("");
    public static readonly State<string> Artist = State("");
    public static readonly State<string> Album = State("");
    public static readonly State<string> Url = State("");
    public static readonly State<double> LengthSeconds = State(0d);
    public static readonly State<string> Thumbnail = State("");

    public static void Set(SearchResult now)
    {
        Id.Value = now.Id;
        Name.Value = now.Name ?? "";
        Artist.Value = now.Artist ?? "";
        Album.Value = now.Album ?? "";
        Url.Value = Songs.DownloadUrl(now.Id);
        LengthSeconds.Value = Lib.SpanSeconds(now.Duration);
        Thumbnail.Value = now.ThumbnailUrl ?? "";
    }

    public static void Clear()
    {
        ListenHistory.End("stopped");
        Id.Value = "";
        Name.Value = "";
        Artist.Value = "";
        Album.Value = "";
        Url.Value = "";
        LengthSeconds.Value = 0;
        Thumbnail.Value = "";
    }
}

public static class Queue
{
    public static readonly State<List<SearchResult>> Items = State(new List<SearchResult>());
    public static readonly State<int> CurrentIndex = State(0);
    public static bool Shuffled;
    public static Action<string>? Remote;

    private static int IndexOf(SearchResult item) => Items.Peek.FindIndex(candidate => ReferenceEquals(candidate, item));

    public static void Add(SearchResult item)
    {
        if (Remote != null)
        {
            Remote($"add {item.Id}");
            return;
        }

        var items = Items.Peek;
        if (items.Count > 0 && CurrentIndex.Peek + 1 >= items.Count && AudioState.CurrentSeconds.Peek + 1 >= Current.LengthSeconds.Peek)
        {
            Items.Update(list => list.Add(item));
            NextTrack("autoplay");
            return;
        }

        Items.Update(list => list.Add(item));
        if (Items.Peek.Count != 1) return;
        SetCurrent("chosen");
    }

    public static void RemoveItem(SearchResult item)
    {
        var index = IndexOf(item);
        if (index >= 0) RemoveIndex(index);
    }

    public static void RemoveIndex(int index)
    {
        if (index < 0 || index >= Items.Peek.Count) return;
        if (Remote != null)
        {
            Remote($"remove {index}");
            return;
        }

        var wasCurrent = index == CurrentIndex.Peek;
        Items.Update(list => list.RemoveAt(index));
        if (index < CurrentIndex.Peek) CurrentIndex.Value--;
        if (!wasCurrent) return;
        if (CurrentIndex.Peek >= Items.Peek.Count) CurrentIndex.Value = Items.Peek.Count - 1;
        if (CurrentIndex.Peek < 0)
        {
            CurrentIndex.Value = 0;
            return;
        }

        SetCurrent("autoplay");
    }

    public static void PlayNow(SearchResult item)
    {
        if (Remote != null)
        {
            Remote($"add {item.Id}");
            return;
        }

        var insertAt = Items.Peek.Count > 0 ? CurrentIndex.Peek + 1 : 0;
        Items.Update(list => list.Insert(insertAt, item));
        CurrentIndex.Value = insertAt;
        SetCurrent("chosen");
    }

    public static void PlayNext(SearchResult item)
    {
        if (Remote != null)
        {
            Remote($"addnext {item.Id}");
            return;
        }

        if (Items.Peek.Count == 0)
        {
            Items.Update(list => list.Add(item));
            SetCurrent("chosen");
            return;
        }

        Items.Update(list => list.Insert(CurrentIndex.Peek + 1, item));
    }

    public static void PlayIndex(int index)
    {
        if (index < 0 || index >= Items.Peek.Count) return;
        if (Remote != null)
        {
            Remote($"skipto {index}");
            return;
        }

        CurrentIndex.Value = index;
        SetCurrent("chosen");
    }

    public static void SetNext(int target)
    {
        if (Remote != null)
        {
            Remote($"setnext {target}");
            return;
        }

        var items = Items.Peek;
        if (target == CurrentIndex.Peek || target >= items.Count || target < 0) return;
        if (CurrentIndex.Peek > target) CurrentIndex.Value--;
        Items.Update(list =>
        {
            var moved = list[target];
            list.RemoveAt(target);
            list.Insert(CurrentIndex.Peek + 1, moved);
        });
    }

    public static void MoveNext(SearchResult item)
    {
        var at = IndexOf(item);
        if (at != -1) SetNext(at);
    }

    public static void MoveLast(SearchResult item)
    {
        var at = IndexOf(item);
        if (at != -1) Move(at, Items.Peek.Count - 1);
    }

    public static int Find(SearchResult item) => IndexOf(item);

    public static void Move(int from, int to)
    {
        if (Remote != null)
        {
            Remote($"move {from} {to}");
            return;
        }

        var items = Items.Peek;
        if (from == to || from < 0 || from >= items.Count || to < 0 || to >= items.Count) return;
        Items.Update(list =>
        {
            var moved = list[from];
            list.RemoveAt(from);
            list.Insert(to, moved);
        });
        var current = CurrentIndex.Peek;
        if (from == current) CurrentIndex.Value = to;
        else if (from < current && to >= current) CurrentIndex.Value--;
        else if (from > current && to <= current) CurrentIndex.Value++;
    }

    public static void Shuffle()
    {
        if (Remote != null)
        {
            Remote("shuffle");
            return;
        }

        var first = CurrentIndex.Peek + 1;
        var items = Items.Peek;
        if (items.Count - first < 2) return;
        var upcoming = items.Skip(first).ToArray();
        System.Random.Shared.Shuffle(upcoming);
        Items.Value = [.. items.Take(first), .. upcoming];
        Shuffled = true;
    }

    public static void ReplaceWith(IEnumerable<SearchResult> tracks)
    {
        var list = tracks.ToList();
        if (Remote != null)
        {
            foreach (var item in list) Remote($"add {item.Id}");
            return;
        }

        if (list.Count == 0) return;
        Items.Value = list;
        CurrentIndex.Value = 0;
        Shuffled = false;
        SetCurrent("collection");
    }

    public static void ClearOthers()
    {
        if (Remote != null)
        {
            Remote("clear");
            return;
        }

        var items = Items.Peek;
        var index = CurrentIndex.Peek;
        Items.Value = index < items.Count ? [items[index]] : [];
        CurrentIndex.Value = 0;
        Shuffled = false;
    }

    public static void PreviousTrack()
    {
        if (Remote != null)
        {
            Remote("previous");
            return;
        }

        var items = Items.Peek;
        if (items.Count < 1) return;
        if (CurrentIndex.Peek > items.Count) CurrentIndex.Value = items.Count - 1;
        if (CurrentIndex.Peek - 1 <= -1)
        {
            AudioState.CurrentSeconds.Value = 0;
            ListenHistory.Begin(items[CurrentIndex.Peek], "previous", Shuffled);
            return;
        }

        CurrentIndex.Value--;
        SetCurrent("previous");
    }

    public static void PreloadNext()
    {
        var next = CurrentIndex.Peek + 1;
        if (next < Items.Peek.Count) Songs.Preload(Items.Peek[next].Id);
    }

    public static void NextTrack(string reason)
    {
        if (Remote != null)
        {
            Remote("next");
            return;
        }

        var items = Items.Peek;
        if (items.Count < 1) return;
        if (CurrentIndex.Peek + 1 >= items.Count)
        {
            AudioState.Paused.Value = true;
            return;
        }

        CurrentIndex.Value++;
        SetCurrent(reason);
    }

    public static void SetCurrent(string reason)
    {
        AudioState.CurrentSeconds.Value = 0;
        AudioState.Paused.Value = false;
        var now = Items.Peek[CurrentIndex.Peek];
        Current.Set(now);
        ListenHistory.Begin(now, reason, Shuffled);
    }
}

public static class Skipped
{
    private const int Limit = 3;
    private static int _streak;

    public sealed record Skip(SearchResult Track, string Reason);

    public static readonly State<List<Skip>> Tracks = State(new List<Skip>());
    public static readonly State<bool> Stopped = State(false);

    public static bool Add(SearchResult track, string reason)
    {
        Tracks.Update(list =>
        {
            var known = list.FindIndex(skip => skip.Track.Id == track.Id);
            if (known >= 0) list[known] = new Skip(track, reason);
            else list.Add(new Skip(track, reason));
        });
        Stopped.Value = ++_streak >= Limit;
        return !Stopped.Peek;
    }

    public static void Loaded() => _streak = 0;

    public static void Dismiss()
    {
        Tracks.Value = [];
        Stopped.Value = false;
    }
}

public static class User
{
    public static readonly State<string?> Username = State<string?>(null);
    public static readonly State<string?> AvatarUrl = State<string?>(null);
    public static void Choose(string name) => Username.Value = name.Trim();
}

public static class Advanced
{
    public static readonly (int Milliseconds, string Label)[] Vibrations = [(0, "Off"), (5, "Short"), (10, "Medium"), (20, "Long")];
    public static readonly State<bool> TrackTools = State(false);
    public static readonly State<int> VibrationMs = State(10);
    public static readonly State<bool> LogSync = State(true);
}

public static class RollSources
{
    private const string StorageKey = "musicrain.roll-sources";
    public const int FirstLibraryPercent = 60;

    private sealed record Saved(bool? YouTube, bool? Deezer);

    public static readonly State<bool> YouTube = State(Storage.GetJson<Saved>(StorageKey)?.YouTube ?? true);
    public static readonly State<bool> Deezer = State(Storage.GetJson<Saved>(StorageKey)?.Deezer ?? true);

    public static void Toggle(string source)
    {
        var signal = source == "youTube" ? YouTube : Deezer;
        signal.Value = !signal.Peek;
        Storage.SetJson(StorageKey, new Saved(YouTube.Peek, Deezer.Peek));
    }

    public static (int Library, int YouTube, int Deezer) Shares(int libraryPercent, bool youTube, bool deezer, bool split)
    {
        var online = youTube || deezer ? 100 - libraryPercent : 0;
        var youTubeShare = !youTube ? 0 : deezer && split ? (int)Math.Ceiling(online / 2d) : online;
        return (100 - online, youTubeShare, online - youTubeShare);
    }
}

public static class SearchField
{
    /// <summary>The header's field: what the URL's term says, until someone types.</summary>
    public static readonly State<string> Term = State("");
}
