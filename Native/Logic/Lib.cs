using Sundex.Reactive;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Musicrain.Logic;

/// <summary>lib/time, artists, cover, source, lyrics, paging and admin: the logic with no UI attached.</summary>
public static partial class Lib
{
    public const int Row = 160;
    public const int Card = 480;
    public const int Step = 50;

    public static string TimeString(double seconds)
    {
        var total = (long)Math.Max(0, Math.Floor(double.IsFinite(seconds) ? seconds : 0));
        var days = total / 86400;
        var hours = total % 86400 / 3600;
        var minutes = total % 3600 / 60;
        var rest = total % 60;
        if (days > 0) return $"{days}d {hours}:{minutes:00}:{rest:00}";
        return hours > 0 ? $"{hours}:{minutes:00}:{rest:00}" : $"{minutes}:{rest:00}";
    }

    public static double SpanSeconds(string? span)
    {
        if (string.IsNullOrEmpty(span)) return 0;
        var days = 0d;
        var clock = span;
        var match = DaySpan().Match(span);
        if (match.Success)
        {
            days = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            clock = match.Groups[2].Value;
        }

        double total = 0;
        var parts = clock.Split(':');
        for (var index = 0; index < parts.Length; index++)
        {
            var part = parts[parts.Length - 1 - index];
            var dot = part.IndexOf('.');
            if (dot >= 0) part = part[..dot];
            total += (double.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0) * Math.Pow(60, index);
        }

        return days * 86400 + total;
    }

    [GeneratedRegex(@"^(\d+)\.(\d+:\d+:.*)$")]
    private static partial Regex DaySpan();

    [GeneratedRegex(@"\s*,\s*|\s+&\s+")]
    private static partial Regex ArtistSeparator();

    public static List<string> SplitArtists(string? artist) =>
        ArtistSeparator().Split(artist ?? "").Select(name => name.Trim()).Where(name => name.Length > 0).ToList();

    public static string HeroArtist(string? artist) => SplitArtists(artist).FirstOrDefault() ?? "";

    public static string? Cover(string? url, int? size = null)
    {
        if (string.IsNullOrEmpty(url)) return null;
        if (!url.StartsWith("cover://") && !url.StartsWith("http://") && !url.StartsWith("https://")) return url;
        return $"{Api.Base}/Cover/Get?url={Api.Escape(url)}{(size != null ? $"&size={size}" : "")}";
    }

    /// <summary>A cover's URL, or the bundled blank square for a track with none, as the web app's &lt;img&gt; fallback.</summary>
    public static string CoverOrEmpty(string? url, int? size = null) => Cover(url, size) ?? "Assets/empty.png";

    public static (string Name, string Badge) SourceOf(string? id) =>
        id?.StartsWith("audio://") == true ? ("Local", "gold")
        : id?.StartsWith("deezer://") == true ? ("Deezer", "deezer")
        : id?.StartsWith("yt://") == true ? ("YouTube", "ember")
        : ("Unknown", "surface-400");

    public static int ActiveIndexAt(IReadOnlyList<LyricLine> lines, double seconds)
    {
        int low = 0, high = lines.Count - 1, found = -1;
        while (low <= high)
        {
            var middle = (low + high) >> 1;
            var at = lines[middle].At;
            if (at == null || at <= seconds)
            {
                found = middle;
                low = middle + 1;
            }
            else
            {
                high = middle - 1;
            }
        }

        return found;
    }

    public static List<string> KeysOf(IEnumerable<SearchResult> items)
    {
        var seen = new Dictionary<string, int>();
        var keys = new List<string>();
        foreach (var item in items)
        {
            var copy = seen.GetValueOrDefault(item.Id);
            seen[item.Id] = copy + 1;
            keys.Add($"{item.Id}#{copy}");
        }

        return keys;
    }

    public static SearchResult ToSnapshot(SearchResult item) => new()
    {
        Id = item.Id,
        Name = item.Name,
        Artist = item.Artist,
        Album = item.Album,
        Duration = item.Duration,
        ThumbnailUrl = item.ThumbnailUrl
    };

    public static string CoverFor(PlaylistSummary playlist)
    {
        if (playlist.CoverUrl != null)
        {
            var version = DateTimeOffset.TryParse(playlist.UpdatedUtc, out var updated) ? $"?v={updated.ToUnixTimeMilliseconds()}" : "";
            return Api.Origin + playlist.CoverUrl + version;
        }

        return CoverOrEmpty(playlist.FirstTrackThumbnailUrl, Card);
    }

    public static string Ago(string iso)
    {
        if (!DateTimeOffset.TryParse(iso, out var at)) return "";
        var seconds = Math.Abs((long)(DateTimeOffset.UtcNow - at).TotalSeconds);
        if (seconds < 60) return $"{seconds}s";
        if (seconds < 3600) return $"{Math.Round(seconds / 60d)}m";
        return $"{Math.Round(seconds / 3600d)}h";
    }

    public static string Bytes(double? bytes)
    {
        if (bytes is null or 0) return "0 B";
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        var power = Math.Min((int)Math.Floor(Math.Log(bytes.Value) / Math.Log(1024)), units.Length - 1);
        var value = bytes.Value / Math.Pow(1024, power);
        return power > 0 ? $"{value.ToString("F1", CultureInfo.InvariantCulture)} {units[power]}" : $"{value:F0} {units[power]}";
    }

    public static string Dec(string path)
    {
        try
        {
            return Uri.UnescapeDataString(path);
        }
        catch
        {
            return path;
        }
    }

    public static string Clock(string? span) => string.IsNullOrEmpty(span) ? "—" : span.Split('.')[0];

    public static string StatusTone(int status) =>
        status >= 500 ? "text-ember" : status >= 400 ? "text-gold" : status is >= 200 and < 300 ? "text-primary-500" : "text-fog";

    public static string Number(long value) => value.ToString("N0", CultureInfo.InvariantCulture);

    public static (int Page, int Pages, int Last, int From, int To) Pager(int total, int offset, int take)
    {
        var pages = Math.Max(1, (int)Math.Ceiling((double)total / take));
        return (offset / take + 1, pages, (pages - 1) * take, total > 0 ? offset + 1 : 0, Math.Min(total, offset + take));
    }

    public const string Mixed = "—";

    public static string Shared<T>(IReadOnlyList<T> rows, Func<T, string> read)
    {
        var first = read(rows[0]);
        return rows.All(row => read(row) == first) ? first : Mixed;
    }

    public sealed record BatchValues(string Titles, string Artists, string Album);

    public static (List<KeyValuePair<string, string>> Fields, List<string> Summary, string? Error) BatchFields(BatchValues before, BatchValues after)
    {
        var fields = new List<KeyValuePair<string, string>>();
        var summary = new List<string>();

        static List<string> List(string value) => value.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0).ToList();

        if (after.Titles != before.Titles)
        {
            var titles = List(after.Titles);
            if (titles.Count == 0) return (fields, summary, "A song needs at least one title. Type one, or put back what was there.");
            fields.AddRange(titles.Select(title => new KeyValuePair<string, string>("title", title)));
            summary.Add($"titles → {string.Join(" / ", titles)}");
        }

        if (after.Artists != before.Artists)
        {
            var artists = List(after.Artists);
            fields.AddRange((artists.Count > 0 ? artists : [""]).Select(artist => new KeyValuePair<string, string>("artist", artist)));
            summary.Add(artists.Count > 0 ? $"artists → {string.Join(" / ", artists)}" : "artists cleared");
        }

        var album = after.Album.Trim();
        if (album != before.Album.Trim())
        {
            fields.Add(new KeyValuePair<string, string>("album", album));
            summary.Add(album != "" ? $"album → {album}" : "album cleared");
        }

        return (fields, summary, null);
    }
}

/// <summary>lib/rollHistory: every roll kept, so back puts the previous one back on screen.</summary>
public sealed class Roll
{
    public SearchResult? Hero;
    public State<List<SearchResult?>> ArtistSongs = new([]);
    public State<List<SearchResult?>> Picks = new([]);
    public LocalVariant? Variant;
}

public static class RollHistory
{
    private static readonly List<Roll> Rolls = [];

    public static int Record(Roll roll)
    {
        Rolls.Add(roll);
        return Rolls.Count - 1;
    }

    public static Roll? At(int index) => index >= 0 && index < Rolls.Count ? Rolls[index] : null;
}
