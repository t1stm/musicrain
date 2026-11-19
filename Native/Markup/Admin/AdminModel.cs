using System.Text.Json;
using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Reactive;
using KV = System.Collections.Generic.KeyValuePair<string, string>;

namespace Musicrain.Markup;

/// <summary>What the admin documents share: service names and headlines, cards, prompts and the cache browsers' kept state.</summary>
public static class AdminModel
{
    public sealed record ServiceRow(string Name, bool Up, string Line);

    public sealed record ServiceCard(string Name, bool Up, string? Permission, string Headline, string? Error);

    public sealed record Card(string Value, string Label, double? Bar = null);

    /// <summary>What an action asks for before it runs: a value (text or password), with a minimum length.</summary>
    public sealed record Prompt(string Name, string Message, string Kind, string Initial = "", int? MinLength = null);

    public static KV Pair(string key, object? value) => new(key, value?.ToString() ?? "");

    public static string ShortName(string name) => name.StartsWith("gaida-") ? name["gaida-".Length..] : name;

    public static string Headline(ServiceStatus service)
    {
        if (service.Snapshot is not { ValueKind: JsonValueKind.Object } snapshot) return "";
        var json = new JsonView(snapshot);
        return ShortName(service.Name) switch
        {
            "dunav" => $"{json.Count("count")} entries",
            "dom" => $"{json.Items("users").Count} accounts · {json.Items("playlists").Count} playlists",
            "local" => json.Flag("scanning") ? "scanning…" : $"{json.Count("songs")} songs",
            "selo" => $"{json.Count("count")} rooms",
            "bot" => $"{json.Items("accounts").Count} accounts · {json.Items("players").Count} playing",
            "deezer" => $"{json.Count("results")} tracks · {json.Count("count")} downloaded",
            "youtube" => $"{json.Count("results")} results · {json.Count("downloads")} downloaded",
            "spotify" => $"{json.Count("results")} remembered",
            _ => ""
        };
    }

    public static readonly JsonView EmptySnapshot = new(JsonDocument.Parse("{}").RootElement);

    /// <summary>A cache browser's search, page and rows, kept per table so leaving and coming back finds them as they were.</summary>
    public sealed class Browse
    {
        public State<string> Query { get; } = new("");
        public State<string> Draft { get; } = new("");
        public State<bool> Filtered { get; } = new(false);
        public State<int> Offset { get; } = new(0);
        public State<string?> Top { get; } = new(null);
        public State<JsonView?> Page { get; } = new(null);
        public State<string> Error { get; } = new("");
    }

    private static readonly Dictionary<string, Browse> Kept = [];

    public static Browse BrowseOf(string target, string table)
    {
        var key = $"{target}/{table}";
        if (!Kept.TryGetValue(key, out var browse)) Kept[key] = browse = new Browse();
        return browse;
    }

    public static string Stamped(string? iso) => DateTimeOffset.TryParse(iso, out var at) ? at.LocalDateTime.ToString("d") : "—";
}
