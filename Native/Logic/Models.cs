using System.Text.Json;
using System.Text.Json.Serialization;

namespace Musicrain.Logic;

public sealed record Origin(string Kind, string? Id = null);

public sealed record SearchResult
{
    public string Id { get; init; } = "";
    public string? Name { get; init; }
    public string? Artist { get; init; }
    public string? Album { get; init; }
    public string? ContentUrl { get; init; }
    public string Duration { get; init; } = "00:00:00";
    public string? ThumbnailUrl { get; init; }

    /// <summary>Who added it to a playlist; null for the owner. Only a playlist's rows carry it.</summary>
    public string? AddedBy { get; init; }

    /// <summary>Where it entered the queue from, for the listening history. Never goes over the wire.</summary>
    [JsonIgnore] public Origin? Origin { get; init; }
}

public sealed record QueryResolution(string Kind, string Query, SearchResult? Result, string? PlaylistId);

public sealed record BrowseFolder(string Name, string Path, int Songs);

public sealed record BrowseLevel(string Path, List<BrowseFolder> Folders, List<SearchResult> Files);

public sealed record LocalVariant(string Match, double Score, int DurationDeltaSeconds, List<string> YouTubeTags, List<string> LibraryTags, SearchResult Result);

public sealed record LyricLine(double? At, string Text);

public sealed record Matched(string Title, string? Artist, double Length);

public sealed record Lyrics(string Type, string? Source, List<LyricLine> Lines, string Text, Matched? Matched);

public sealed record Session(string Username, string Token, string ExpiresUtc);

public sealed record Me(string Id, string Username, string CreatedUtc, string ExpiresUtc, string? Role, List<string>? Permissions);

public sealed record Invite(string Code, string ExpiresUtc, List<string> Joined);

public sealed record InvitePeek(string Username, string ExpiresUtc);

public sealed record AcceptAnswer(string Username, bool AlreadyFriends);

public sealed record SavedSettings(Dictionary<string, JsonElement>? Settings, string? UpdatedUtc);

public record PlaylistSummary
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string Owner { get; init; } = "";
    public string Visibility { get; init; } = "private";
    public List<string> Collaborators { get; init; } = [];
    public int TrackCount { get; init; }
    public string Duration { get; init; } = "00:00:00";
    public string? CoverUrl { get; init; }
    public string? FirstTrackId { get; init; }
    public string? FirstTrackThumbnailUrl { get; init; }
    public string CreatedUtc { get; init; } = "";
    public string UpdatedUtc { get; init; } = "";
}

public sealed record Playlist : PlaylistSummary
{
    public int Revision { get; init; }
    public List<SearchResult> Tracks { get; init; } = [];
}

public sealed class PlaylistEdit
{
    public string? Name { get; set; }
    public string? Visibility { get; set; }
    public List<string>? Collaborators { get; set; }
    public List<SearchResult>? Tracks { get; set; }
    public int? Revision { get; set; }
}

public sealed record AppendAnswer(bool Added, PlaylistSummary Playlist);

public sealed record Play(string Id, string TrackId, string StartedUtc, long PlayedMs, long DurationMs, string? EndReason);

public sealed record HistoryPage(List<Play> Plays, string? Next);

public sealed record RecentPlay(string TrackId, string StartedUtc);

public sealed record Resolved(string Id, SearchResult Result);

public sealed record Room(string RoomID, string Name, string Description);

public sealed class PlayBody
{
    public string TrackId { get; set; } = "";
    public string StartedUtc { get; set; } = "";
    public int UtcOffsetMinutes { get; set; }
    public long DurationMs { get; set; }
    public long PlayedMs { get; set; }
    public string StartReason { get; set; } = "";
    public string? EndReason { get; set; }
    public string SourceKind { get; set; } = "";
    public string? SourceId { get; set; }
    public string SessionId { get; set; } = "";
    public int SessionPosition { get; set; }
    public string Platform { get; set; } = "web";
    public string DeviceKind { get; set; } = "desktop";
    public bool Shuffled { get; set; }

    public PlayBody Clone() => (PlayBody)MemberwiseClone();
}

public sealed record Permission(string Name, string Description);

public sealed record StaffMember(string Username, string Role, List<string> Permissions);

public sealed class StaffList
{
    public List<Permission> Permissions { get; set; } = [];
    public List<StaffMember> Staff { get; set; } = [];
    public bool KeyWaiting { get; set; }
}

public sealed record ServiceStatus(string Name, string Url, string? Permission, bool Up, JsonElement? Snapshot, string? Error);

public sealed record FleetSnapshot(string At, List<ServiceStatus> Services);

public sealed record RequestRow(string At, string Method, string Path, int Status, [property: JsonPropertyName("ms")] double Milliseconds);

public sealed record AuditEntry(string At, string Who, string Target, string Action, string Parameters, int Status, string? Error);

public sealed class AudioApiError(string message, int status) : Exception(message)
{
    public int Status { get; } = status;
}
