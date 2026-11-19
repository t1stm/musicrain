using Sundex.Reactive;
using System.Globalization;
using System.Text.Json;

namespace Musicrain.Logic;

/// <summary>
///     A piece of an admin snapshot. The views read a few fields of shapes that vary per service, and
///     equal JSON is an equal row, so a poll that changed nothing rebuilds nothing.
/// </summary>
public sealed class JsonView(JsonElement element) : IEquatable<JsonView>
{
    private string? _raw;

    public JsonElement Element { get; } = element;
    public string Raw => _raw ??= Element.GetRawText();

    private bool Get(string name, out JsonElement value)
    {
        value = default;
        return Element.ValueKind == JsonValueKind.Object && Element.TryGetProperty(name, out value);
    }

    public string? Text(string name)
    {
        if (!Get(name, out var value)) return null;
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Null or JsonValueKind.Undefined => null,
            _ => value.GetRawText()
        };
    }

    public double Number(string name) => Get(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetDouble() : 0;
    public bool HasNumber(string name) => Get(name, out var value) && value.ValueKind == JsonValueKind.Number;
    public bool Flag(string name) => Get(name, out var value) && value.ValueKind == JsonValueKind.True;
    public JsonView? Child(string name) => Get(name, out var value) && value.ValueKind == JsonValueKind.Object ? new JsonView(value) : null;
    public List<JsonView> Items(string name) => Get(name, out var value) && value.ValueKind == JsonValueKind.Array ? value.EnumerateArray().Select(item => new JsonView(item)).ToList() : [];
    public List<string> Strings(string name) => Items(name).Select(entry => entry.Element.GetString() ?? "").ToList();

    /// <summary>A number as <c>toLocaleString</c> writes it, or 0 for anything else.</summary>
    public string Count(string name) => Lib.Number((long)Number(name));

    public string Pretty => JsonSerializer.Serialize(Element, new JsonSerializerOptions { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping });

    public static string Scalar(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString() ?? "",
        JsonValueKind.Number => value.GetDouble().ToString(CultureInfo.InvariantCulture),
        _ => value.GetRawText()
    };

    public bool Equals(JsonView? other) => other != null && other.Raw == Raw;
    public override bool Equals(object? obj) => Equals(obj as JsonView);
    public override int GetHashCode() => Raw.GetHashCode();
}
