using System.Reflection;
using Musicrain;
#if DEBUG || PROBE
using Musicrain.Core;
#endif
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using Serilog;
using Serilog.Templates;
using Serilog.Templates.Themes;
using Sundex.Engine;

int width = 1280, height = 800, fps = 0;
string? route = null;
for (var index = 0; index < args.Length - 1; index++)
    switch (args[index])
    {
        case "-w" or "--width": width = int.Parse(args[++index]); break;
        case "-h" or "--height": height = int.Parse(args[++index]); break;
        case "-f" or "--fps-limit": fps = int.Parse(args[++index]); break;
        case "--route": route = args[++index]; break;
    }

var logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console(new ExpressionTemplate(
        "[{@t:HH:mm:ss} {@l:u3}{#if SourceContext is not null} {Substring(SourceContext, LastIndexOf(SourceContext, '.') + 1)}{#end}] {@m}\n{@x}",
        theme: TemplateTheme.Code))
#if DEBUG
    .MinimumLevel.Debug()
#else
    .MinimumLevel.Information()
#endif
    .CreateLogger();
App.Log = logger;

// Sundex's GPUTexture uploads a frame only when its pixels sit in one buffer, and ImageSharp
// splits anything over about 4 MiB: a window-sized blurred cover at 1920x1080 is 8.3 MB.
// Visualizer sets the same flag at startup.
SixLabors.ImageSharp.Configuration.Default.PreferContiguousImageBuffers = true;

using var game = new MusicrainGame(logger, [Assembly.GetExecutingAssembly()], new GameWindowSettings { UpdateFrequency = fps }, new NativeWindowSettings
{
    ClientSize = (width, height),
    Vsync = fps > 0 ? VSyncMode.Off : VSyncMode.On,
    APIVersion = new Version(3, 3),
    Title = "musicrain",
    Flags = ContextFlags.ForwardCompatible
}, "musicrain");
App.Game = game;

game.Enqueue(instance => instance.SceneManager.LoadScene<MainScene>("main", _ => new MainScene(instance, route)));
game.Enqueue(instance => instance.SceneManager.TransitionTo("main"));
game.Run();


sealed class MusicrainGame(ILogger logger, Assembly[] assemblies, GameWindowSettings settings,
    NativeWindowSettings window, string id) : Game(logger, assemblies, settings, window, id)
{
#if DEBUG || PROBE
    protected override void OnAfterRenderPass() => Probe.Capture(Device, FramebufferSize.X, FramebufferSize.Y);
#endif
}
