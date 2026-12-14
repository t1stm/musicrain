using Musicrain.Core;
using Musicrain.Markup;
using Musicrain.Stores;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Sundex.Components;
using Sundex.Components.Abstractions;
using Sundex.Components.Abstractions.Values;
using Sundex.Components.Panels;
using Sundex.Engine;
using Sundex.Engine.AssetManagement.Extensions;
using Sundex.Engine.AssetManagement.Types.Asset;
using Sundex.Engine.Input;
using Sundex.Engine.Scenes;
using Sundex.Engine.Scenes.Arguments;
using Sundex.Engine.Text.Fonts;
using Sundex.Markup;

namespace Musicrain;

/// <summary>The one scene: one UI context, the shell document as its root, and the input routing a page expects.</summary>
public sealed class MainScene : Scene
{
    private static readonly string[] Faces =
    [
        "Golos-400", "Golos-500", "Golos-600",
        "Unbounded-200", "Unbounded-300", "Unbounded-400", "Unbounded-500",
        "JetBrainsMono-400", "JetBrainsMono-500", "JetBrainsMono-700",
        "Heroicons"
    ];

    private readonly UICamera _camera;
    private readonly string? _route;
    private readonly UIContext _ui;
    private readonly SundexContext<AppContext> _sundex;
    private UIElement? _root;
    private Vector2 _scale = Vector2.One;
    private CursorType _cursor;

    public MainScene(GameRuntime runtime, string? route) : base(runtime)
    {
        _route = route;
        var size = runtime.ClientSize;
        if (runtime.TryGetScreenScale(out var scaleX, out var scaleY)) _scale = new Vector2(scaleX, scaleY);
        _camera = new UICamera(Vector3.Zero, new Vector2i((int)(size.X / _scale.X), (int)(size.Y / _scale.Y)));
        _camera.UpdateMatrix();

        _ui = new UIContext
        {
            Camera = _camera,
            PixelScale = _scale,
            RequestCursor = type => _cursor = type
        };
        RegisterFonts();

        App.Context = new AppContext();
        App.Context.Viewport.Width.Value = _camera.Width;
        App.Context.Viewport.Height.Value = _camera.Height;
        // Volume.svelte's slider starts at 50% on a desktop and 100% on a phone, and writes it
        // through to the audio state as soon as it mounts.
        AudioState.Volume.Value = _camera.Width < 640 ? 1 : 0.5;
        _sundex = new SundexContext<AppContext>(_ui, App.Context);
    }

    private void RegisterFonts()
    {
        var fonts = (FontProvider)_ui.FontProvider;
        foreach (var face in Faces)
        {
            var asset = AssetProvider.Load<AssetStream, AssetInfo>(new AssetInfo { Location = $"Assets/Fonts/{face}.ttf" });
            using var stream = asset.Stream;
            fonts.AddFont(face, stream);
        }

        // The interface font is Golos: every label that names no font of its own is in it.
        fonts.Alias(UIContext.DefaultFont, "Golos-500");
    }

    public override void Initialize(InitArguments initArguments)
    {
    }

    public override void Start()
    {
    }

    public override void TransitionedTo()
    {
        if (_root != null) return;
        Account.Load();
        Settings.Load();
        ListenHistory.Init();
        Audio.Player.Start();
        if (_route != null) Router.Goto(_route, true);

        // The shell, and over it the top layer every <portal> puts its dialogs and popovers in.
        var root = new FlexPanel(_ui)
        {
            Width = LiteralOrComputable.Percent(100),
            Height = LiteralOrComputable.Percent(100)
        };
        var overlay = new FlexPanel(_ui)
        {
            Position = Placement.Absolute,
            Left = 0,
            Top = 0,
            Right = 0,
            Bottom = 0,
            PointerEvents = PointerEvents.Children,
            ZIndex = 400
        };
        _ui.OverlayHost = overlay;
        root.AddChild(new Shell(_sundex).Create());
        root.AddChild(overlay);
        _root = root;
        _root.DrawTo(_ui);
#if DEBUG || PROBE
        Probe.Root = _root;
        Perf.Sheet = _sundex.LoadStyleSheet;
        Probe.Start();
#endif
        Logger.Information("[Boot] Handed off to {Scene}", nameof(MainScene));
    }

    public override void Update(UpdateArguments updateArgs)
    {
#if DEBUG || PROBE
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        _root?.Layout();
        Perf.Layout(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
#else
        _root?.Layout();
#endif
        // What an element asked for from its Update during the last render (a slider's thumb),
        // else what the hovered elements name.
        var type = _cursor != CursorType.Default ? _cursor : _ui.CursorAtPointer;
        _cursor = CursorType.Default;
        var cursor = type switch
        {
            CursorType.Pointer => MouseCursor.PointingHand,
            CursorType.Text => MouseCursor.IBeam,
            CursorType.ResizeX => MouseCursor.ResizeEW,
            CursorType.ResizeY => MouseCursor.ResizeNS,
            _ => MouseCursor.Default
        };
        if (Runtime.Host.Cursor != cursor) Runtime.Host.Cursor = cursor;
    }

    public override void Render(RenderArguments renderArgs)
    {
#if DEBUG || PROBE
        var start = System.Diagnostics.Stopwatch.GetTimestamp();
        _ui.Render(renderArgs.Commands);
        Perf.Render(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
#else
        _ui.Render(renderArgs.Commands);
#endif
    }

    public override void Resize(int width, int height)
    {
        float scaledWidth = width, scaledHeight = height;
        if (Runtime.TryGetScreenScale(out var scaleX, out var scaleY))
        {
            scaledWidth /= scaleX;
            scaledHeight /= scaleY;
            _scale = new Vector2(scaleX, scaleY);
        }

        _camera.Viewport = new Vector2i((int)scaledWidth, (int)scaledHeight);
        _camera.UpdateMatrix();
        _ui.PixelScale = _scale;
        App.Context.Viewport.Width.Value = (int)scaledWidth;
        App.Context.Viewport.Height.Value = (int)scaledHeight;
        _root?.InvalidateMeasure();
    }

    public override void Shutdown() => Audio.Player.Shutdown();

    public override void FileDrop(string[] locations) => App.DropFiles(locations);

    public override void Keyboard(KeyboardInput state)
    {
    }

    public override void Mouse(PointerInput mouseState, KeyboardInput keyboardState)
    {
        if (_root == null) return;
        _ui.ShiftDown = keyboardState.IsKeyDown(Keys.LeftShift) || keyboardState.IsKeyDown(Keys.RightShift);
        _root.Test(mouseState, _scale);
        if (mouseState.IsButtonPressed(MouseButton.Button4)) Router.Back();
    }

    public override void TextInput(TextInputEventArgs args) => _ui.DispatchTextInput(args);

    public override void KeyDown(KeyboardKeyEventArgs args)
    {
        switch (args.Key)
        {
            case Keys.Escape when Router.CloseLayer():
                break;
            case Keys.Tab when _root != null:
                _ui.MoveFocus(_root, args.Shift);
                break;
            case Keys.Left when args.Alt:
                Router.Back();
                break;
            default:
                _ui.DispatchKeyDown(args);
                break;
        }
    }
}
