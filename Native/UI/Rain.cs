using OpenTK.Mathematics;
using Sundex.Components.Abstractions;
using Sundex.Components.Abstractions.Values;
using Sundex.Components.Attributes;
using Sundex.Components.Panels;
using Sundex.Core.Renderer.Planes;
using Sundex.Core.Renderer.Planes.Uniforms;
using Sundex.Reactive;

namespace Musicrain.UI;

/// <summary>
///     The rain gauge's streak: a gradient falling through a clipped box, for the wait it names.
///     Stylesheet animations only move a panel's own background, so the fall is timed here.
/// </summary>
[MarkupTag("rain")]
public sealed class Rain : FlexPanel
{
    private readonly Panel _streak;

    public Rain(UIContext context) : base(context)
    {
        Overflow = Overflow.Hidden;
        Position = Placement.Absolute;
        Left = Top = Right = Bottom = 0;
        PointerEvents = PointerEvents.None;
        _streak = new Panel(context)
        {
            Position = Placement.Absolute,
            Left = 0,
            Right = 0,
            Height = LiteralOrComputable.Percent(100),
            Background = new GradientPlane
            {
                GradientType = GradientType.Linear,
                GradientColors = [Theme.Primary0 with { W = 0 }, Theme.Primary0 with { W = 0.12f }, Theme.Primary0],
                GradientStops = [0, 0.4f, 1]
            }
        };
        AddChild(_streak);
        Frame.Tick(() =>
        {
            if (IsDisposed) return false;
            if (!Drawn) return true;
            var progress = (float)(Frame.Now % 1500 / 1500);
            _streak.Top = (progress * 2 - 1) * Computed.Height;
            return true;
        });
    }
}

/// <summary>
///     The gate's rain: drops hanging over a hairline, one plane per drop. They fall on a stagger
///     when <see cref="Released" /> turns true, when <see cref="Spent" /> does, or one by one as
///     <see cref="Fallen" /> marks them; <see cref="Dry" /> ones evaporate where they hang.
/// </summary>
[MarkupTag("gate-rain")]
public sealed class GateRain : FlexPanel
{
    private readonly List<Panel> _drops = [];
    private readonly List<Panel> _marks = [];
    private readonly double _started = Frame.Now;
    private double _releasedAt = -1;
    private float[] _offsets = [];

    public GateRain(UIContext context) : base(context)
    {
        Width = LiteralOrComputable.Percent(100);
        Height = 78;
        Shrink = 0;
        BorderBottom = 1;
        BorderColor = Theme.Haze;
        Overflow = Overflow.Hidden;
        GlowColor = Theme.Primary0 with { W = 0.14f };
        Glow = new Vector4(0.5f, 0, 1.2f, 1.3f);
        Frame.Tick(() =>
        {
            if (IsDisposed) return false;
            if (Drawn) Step();
            return true;
        });
    }

    public int Columns
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            Build();
        }
    }

    public Func<int, bool>? Fallen { get; set; }
    public Func<int, bool>? Dry { get; set; }
    public Func<bool>? Released { get; set; }
    public Func<bool>? Spent { get; set; }
    public float Inset { get; set; }

    private void Build()
    {
        foreach (var drop in _drops) drop.Dispose();
        foreach (var mark in _marks) mark.Dispose();
        _drops.Clear();
        _marks.Clear();
        for (var column = 0; column < Columns; column++)
        {
            var drop = new Panel(Context) { Position = Placement.Absolute, Width = 1, Height = 14, Fill = Theme.Primary500, Opacity = 0.85f };
            _drops.Add(drop);
            AddChild(drop);
        }

        for (var column = 0; column < Columns; column++)
        {
            var mark = new Panel(Context) { Position = Placement.Absolute, Bottom = 0, Height = 1, Width = 9, Fill = Theme.Primary0, Opacity = 0 };
            _marks.Add(mark);
            AddChild(mark);
        }

        _offsets = new float[Columns];
        for (var column = 0; column < Columns; column++) _offsets[column] = 18 + column * 11 % 26;
    }

    private void Step()
    {
        var width = Computed.Width;
        if (width <= 0) return;
        var now = Frame.Now;
        var gone = Released?.Invoke() == true;
        if (gone && _releasedAt < 0) _releasedAt = now;
        var spent = Spent?.Invoke() == true;
        for (var column = 0; column < Columns; column++)
        {
            var x = Inset + (width - 2 * Inset) * column / Math.Max(1, Columns - 1);
            var y = Computed.Height - 15 - _offsets[column];
            var alpha = 0.85f;
            var wet = Fallen?.Invoke(column) == true;
            var dry = Dry?.Invoke(column) == true;
            if (wet || gone || spent)
            {
                var from = gone ? _releasedAt + column * 5 : _started;
                var progress = (float)Math.Clamp((now - from) / 340, 0, 1);
                y += _offsets[column] * progress * progress;
                alpha *= 1 - progress;
            }
            else if (dry)
            {
                var progress = (float)Math.Clamp((now - _started) / 500, 0, 1);
                y += (_offsets[column] - 4) * progress * progress;
                alpha *= 1 - progress;
            }

            var drop = _drops[column];
            drop.Left = x;
            drop.Top = y;
            drop.Opacity = alpha;
            var mark = _marks[column];
            mark.Left = x - 4.5f;
            mark.Fill = dry ? Theme.Surface100 : spent ? Theme.Surface300 : Theme.Primary0;
            mark.Opacity = wet || dry ? 1 : 0;
        }
    }
}
