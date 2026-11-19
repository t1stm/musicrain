using Sundex.Reactive;
using System.Text.Json;

namespace Musicrain.Core;

/// <summary><c>localStorage</c>: string keys and values, one JSON file per install.</summary>
public static class Storage
{
    private static readonly string Path = System.IO.Path.Combine(DataDir, "storage.json");
    private static readonly Dictionary<string, string> Values = Load();

    public static string DataDir
    {
        get
        {
            var dir = Environment.GetEnvironmentVariable("MUSICRAIN_DATA") ?? System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "musicrain-native");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    public static string? Get(string key) => Values.GetValueOrDefault(key);

    public static void Set(string key, string value)
    {
        Values[key] = value;
        Save();
    }

    public static void Remove(string key)
    {
        if (Values.Remove(key)) Save();
    }

    public static T? GetJson<T>(string key)
    {
        try
        {
            return Get(key) is { } raw ? JsonSerializer.Deserialize<T>(raw, Json.Options) : default;
        }
        catch (JsonException)
        {
            return default;
        }
    }

    public static void SetJson<T>(string key, T value) => Set(key, JsonSerializer.Serialize(value, Json.Options));

    private static Dictionary<string, string> Load()
    {
        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(Path)) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static void Save()
    {
        try
        {
            File.WriteAllText(Path, JsonSerializer.Serialize(Values));
        }
        catch (IOException exception)
        {
            App.Log.Warning(exception, "[Storage] Could not save");
        }
    }
}

public static class Json
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
}
