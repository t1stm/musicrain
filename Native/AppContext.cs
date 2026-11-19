using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Components.Abstractions;
using Sundex.Reactive;

namespace Musicrain;

/// <summary>
///     The context variables every markup document reads as <c>Context.X</c>: what the whole UI shares.
///     The stores themselves are app-wide modules (as the web app's state modules were); this exposes
///     what the views need of them, grouped the way the views think about it.
/// </summary>
public sealed class AppContext
{
    public AppContext()
    {
        Player = new PlayerState(Viewport);
    }

    public ViewportState Viewport { get; } = new();

    /// <summary>The player's shapes and the dock: UI state the bar, the sheet and the pages share.</summary>
    public PlayerState Player { get; }

    /// <summary>The track menu: any row opens it, the shell shows it.</summary>
    public MenuState Menu { get; } = new();
}

/// <summary>What the menu was opened on, and what its moves do there.</summary>
public sealed record MenuRequest(
    SearchResult? Track,
    BrowseFolder? Folder,
    UIElement? Anchor,
    Action? Next = null,
    Action? Last = null,
    Action<SearchResult>? Replace = null);

/// <summary>
///     Lift.svelte and TrackMenu.svelte: a copy of the row, carried to the middle of the screen, with
///     the actions under it. One at a time; the row it came from fades out while it's open.
/// </summary>
public sealed class MenuState
{
    public State<MenuRequest?> Open { get; } = new(null);

    public void Track(SearchResult track, UIElement? anchor, Action? next = null, Action? last = null, Action<SearchResult>? replace = null) =>
        Show(new MenuRequest(track, null, anchor, next, last, replace));

    public void Folder(BrowseFolder folder, UIElement? anchor) => Show(new MenuRequest(null, folder, anchor));

    private void Show(MenuRequest request)
    {
        if (Open.Peek?.Anchor is { } previous) previous.Opacity = 1;
        if (request.Anchor != null) request.Anchor.Opacity = 0;
        Open.Value = request;
    }

    public void Close()
    {
        if (Open.Peek?.Anchor is { } anchor) anchor.Opacity = 1;
        Open.Value = null;
    }
}

/// <summary>The window's size in UI units, and the breakpoints logic needs (stylesheets use media blocks).</summary>
public sealed class ViewportState
{
    public ViewportState()
    {
        Small = new Computed<bool>(() => Width.Value >= 640);
        Medium = new Computed<bool>(() => Width.Value >= 768);
        Large = new Computed<bool>(() => Width.Value >= 1024);
        Micro = new Computed<bool>(() => Height.Value <= 320);
    }

    public State<int> Width { get; } = new(1280);
    public State<int> Height { get; } = new(800);
    public Computed<bool> Small { get; }
    public Computed<bool> Medium { get; }
    public Computed<bool> Large { get; }

    /// <summary>A window short enough that only the player shows.</summary>
    public Computed<bool> Micro { get; }
}

/// <summary>components/player's shared state: which shape, which dock tab, and what the gauge reads.</summary>
public sealed class PlayerState
{
    private readonly ViewportState _viewport;

    public PlayerState(ViewportState viewport)
    {
        _viewport = viewport;
        Ahead = new Computed<double>(() => Math.Max(AudioState.BufferedSeconds.Value - AudioState.CurrentSeconds.Value, 0));
        Buffering = new Computed<bool>(() =>
            (!AudioState.Paused.Value || RoomSession.AwaitingLoad) && Current.LengthSeconds.Value > 0 &&
            Ahead.Value < Audio.Player.RunwaySeconds && AudioState.BufferedSeconds.Value < Current.LengthSeconds.Value);
    }

    /// <summary>The full-window shape.</summary>
    public State<bool> Full { get; } = new(false);

    /// <summary>Which tab of the sheet is open: "queue", "chat" or null.</summary>
    public State<string?> Dock { get; } = new(null);

    public State<bool> QualityOpen { get; } = new(false);

    /// <summary>Where the quality chip that opened the popover sits: its left, top and width.</summary>
    public (float X, float Y, float Width) QualityAnchor { get; set; }

    /// <summary>Seconds decoded ahead of the playhead.</summary>
    public Computed<double> Ahead { get; }

    /// <summary>Playing (or waiting on a room) with less than the runway decoded: the gauge shows.</summary>
    public Computed<bool> Buffering { get; }

    public void PlayPause()
    {
        if (RoomSession.RoomId.Peek != null) RoomSession.Send("playpause");
        else AudioState.Paused.Value = !AudioState.Paused.Peek;
    }

    public void Expand()
    {
        if (Full.Peek || Current.Name.Peek == "" || _viewport.Micro.Peek) return;
        if (!_viewport.Small.Peek) Dock.Value = null;
        Full.Value = true;
    }

    public void ToggleShape()
    {
        if (Full.Peek) Full.Value = false;
        else Expand();
    }

    public void Toggle(string tab)
    {
        var next = Dock.Peek == tab ? null : tab;
        if (next != null && Full.Peek && !_viewport.Small.Peek) Full.Value = false;
        Dock.Value = next;
    }

    /// <summary>lib/seek.ts: alone it moves the playhead, in a room it asks the room to.</summary>
    public static void Seek(double seconds)
    {
        if (RoomSession.RoomId.Peek == null)
        {
            AudioState.CurrentSeconds.Value = seconds;
            return;
        }

        RoomSession.Send($"seek {seconds.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
    }
}
