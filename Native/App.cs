using Sundex.Reactive;
using Serilog;
using Sundex.Engine;

namespace Musicrain;

/// <summary>What the whole app reaches for. Sundex has no service locator, and this isn't one either: just the few singletons a port of module-level state needs.</summary>
public static class App
{
    public static ILogger Log { get; set; } = Serilog.Core.Logger.None;
    public static Game Game { get; set; } = null!;

    /// <summary>The context variables markup reads; one per app, made by the scene.</summary>
    public static AppContext Context { get; set; } = null!;

    /// <summary>The API base, PUBLIC_API_URL in the web build: compiled in there, an environment variable here.</summary>
    public static string ApiUrl { get; } = (Environment.GetEnvironmentVariable("MUSICRAIN_API") ?? "https://api.gergov.bg/Audio").TrimEnd('/');

    public static string SiteUrl { get; } = Environment.GetEnvironmentVariable("MUSICRAIN_SITE") ?? "https://music.gergov.bg";

    /// <summary><c>&lt;svelte:head&gt;&lt;title&gt;</c>.</summary>
    public static void SetTitle(string title)
    {
        Game.Title = title;
    }

    public static event Action<string[]>? FilesDropped;
    public static void DropFiles(string[] files) => FilesDropped?.Invoke(files);
}
