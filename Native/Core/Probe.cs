#if DEBUG || PROBE
using System.Text;
using OpenTK.Graphics.OpenGL;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using Sundex.Components.Abstractions;
using Sundex.Components.Inputs;
using Sundex.Components.Labels;
using Sundex.Components.Panels;
using Sundex.Reactive;

namespace Musicrain.Core;

/// <summary>
///     Test driving for the headless harness (.claude/skills/musicrain-headless): reads commands from
///     a FIFO, answers in the log. Finds things by what they say rather than by pixels, which break on
///     every layout change. Debug and probe builds only.
/// </summary>
public static class Probe
{
    private static string? _shot;

    /// <summary>The tree the probe searches: the scene's root.</summary>
    public static UIElement? Root { get; set; }

    /// <summary>Reads what was just drawn, before the swap: screenshots of the X window can go stale.</summary>
    public static void Capture(int width, int height)
    {
        if (_shot is not { } path) return;
        _shot = null;
        var pixels = new byte[width * height * 4];
        GL.ReadPixels(0, 0, width, height, OpenTK.Graphics.OpenGL.PixelFormat.Rgba, PixelType.UnsignedByte, pixels);
        Task.Run(() =>
        {
            using var image = SixLabors.ImageSharp.Image.LoadPixelData<Rgba32>(pixels, width, height);
            image.Mutate(ctx => ctx.Flip(FlipMode.Vertical));
            using var opaque = image.CloneAs<Rgb24>();
            opaque.SaveAsPng(path);
            App.Log.Information("[Probe] shot saved {Path}", path);
        });
    }

    public static void Start()
    {
        var path = Environment.GetEnvironmentVariable("MUSICRAIN_PROBE");
        if (string.IsNullOrEmpty(path)) return;
        var thread = new Thread(() =>
        {
            while (true)
            {
                using var reader = new StreamReader(path);
                while (reader.ReadLine() is { } line)
                {
                    var command = line;
                    Frame.Post(() => Run(command));
                }
            }
        }) { IsBackground = true, Name = "probe" };
        thread.Start();
    }

    private static void Run(string line)
    {
        var space = line.IndexOf(' ');
        var verb = space < 0 ? line : line[..space];
        var argument = space < 0 ? "" : line[(space + 1)..];
        switch (verb)
        {
            case "goto":
                Router.Goto(argument);
                App.Log.Information("[Probe] went to {Url}", argument);
                break;
            case "back":
                Router.Back();
                App.Log.Information("[Probe] back to {Url}", Router.Url.Peek);
                break;
            case "find":
                Find(argument);
                break;
            case "findlast":
                Find(argument, true);
                break;
            case "drop":
                App.DropFiles([argument]);
                App.Log.Information("[Probe] dropped {File}", argument);
                break;
            case "tree":
                Tree(argument);
                break;
            case "dump":
                Dump(argument);
                break;
            case "shot":
                _shot = argument;
                break;
            case "mem":
                Memory(argument);
                break;
            case "perf":
                if (argument == "reset") Perf.Reset();
                else Perf.Report(argument);
                break;
            case "scrollrun":
                Perf.ScrollRun(int.TryParse(argument, out var run) ? run : 300);
                break;
            case "bench":
                Perf.Bench();
                break;
            case "frames":
                var left = int.TryParse(argument, out var frames) ? frames : 30;
                Frame.Tick(() =>
                {
                    if (--left > 0) return true;
                    App.Log.Information("[Probe] frames done");
                    return false;
                });
                break;
            case "audio":
                App.Log.Information("[Probe] audio {State}", Audio.Player.Describe());
                break;
            case "focus":
                FocusField(argument);
                break;
            default:
                App.Log.Warning("[Probe] unknown {Verb}", verb);
                break;
        }
    }

    private static IEnumerable<Label> Texts() => Root == null ? [] : Walk(Root);

    private static IEnumerable<Label> Walk(UIElement element)
    {
        if (!element.Visible) yield break;
        if (element is Label text) yield return text;
        if (element is not Panel panel) yield break;
        // Raised layers (a sheet, a menu, a dialog) first, as they are on top.
        foreach (var child in panel.Children.OrderByDescending(child => child.ZIndex))
        foreach (var inner in Walk(child))
            yield return inner;
    }

    /// <summary>The label that reads exactly this before one that contains it, and one in a button before one that isn't.</summary>
    private static void Find(string needle, bool last = false)
    {
        var ranked = Texts().Where(label => label.Text.Contains(needle, StringComparison.Ordinal))
            .OrderByDescending(label => (label.Text == needle ? 2 : 0) + (InButton(label) ? 1 : 0))
            .ToList();
        var top = ranked.FirstOrDefault();
        // Of the equally good matches, the last: a section's button after its heading of the same name.
        var best = last && top != null
            ? ranked.Last(label => label.Text == top.Text && InButton(label) == InButton(top))
            : top;
        if (best == null)
        {
            App.Log.Information("[Probe] missing {Needle}", needle);
            return;
        }

        if (BringIn(best)) Frame.After(80, () => Report(needle, best));
        else Report(needle, best);
    }

    /// <summary>Off the end of a scroller, or under the player that floats over it: scrolled in first, as a person would.</summary>
    private static bool BringIn(UIElement element)
    {
        var y = element.Computed.AbsoluteY + element.Computed.Height / 2;
        for (var ancestor = element.Parent; ancestor != null; ancestor = ancestor.Parent)
            if (ancestor is FlexPanel { ScrollsY: true } scroller &&
                (y < scroller.Computed.AbsoluteY || y > scroller.Computed.AbsoluteY + scroller.Computed.Height * 0.8f))
            {
                scroller.ScrollY += y - scroller.Computed.AbsoluteY - scroller.Computed.Height / 2;
                return true;
            }

        return false;
    }

    private static bool InButton(UIElement element)
    {
        for (UIElement? current = element; current != null; current = current.Parent)
            if (current is Button)
                return true;
        return false;
    }

    private static void Report(string needle, Label text)
    {
        var box = text.Computed;
        App.Log.Information("[Probe] found {Needle} at {X} {Y} {W} {H} in {Layer}: {Text}", needle,
            (int)(box.AbsoluteX + Math.Min(box.Width, 40) / 2), (int)(box.AbsoluteY + box.Height / 2), (int)box.Width,
            (int)box.Height, "ui", text.Text);
    }

    private static void FocusField(string placeholderIndex)
    {
        var fields = new List<TextInput>();
        if (Root != null) CollectFields(Root, fields);
        // By number, or by what its placeholder says.
        var index = int.TryParse(placeholderIndex, out var parsed)
            ? parsed
            : fields.FindIndex(candidate => candidate.Placeholder == placeholderIndex);
        if (index < 0 || index >= fields.Count)
        {
            App.Log.Information("[Probe] no field {Index} of {Count}", index, fields.Count);
            return;
        }

        var field = fields[index];

        void Say()
        {
            var box = field.Computed;
            App.Log.Information("[Probe] field {Index} at {X} {Y}", index, (int)(box.AbsoluteX + box.Width / 2),
                (int)(box.AbsoluteY + box.Height / 2));
        }

        if (BringIn(field)) Frame.After(80, Say);
        else Say();
    }

    private static void CollectFields(UIElement element, List<TextInput> fields)
    {
        if (!element.Visible) return;
        if (element is TextInput field) fields.Add(field);
        if (element is Panel panel)
            foreach (var child in panel.Children.OrderByDescending(child => child.ZIndex))
                CollectFields(child, fields);
    }

    private static void Dump(string file)
    {
        var builder = new StringBuilder();
        foreach (var text in Texts())
        {
            var box = text.Computed;
            builder.Append("ui").Append('\t').Append((int)box.AbsoluteX).Append('\t').Append((int)box.AbsoluteY)
                .Append('\t').Append((int)box.Width).Append('\t').Append((int)box.Height).Append('\t')
                .Append(text.Text.Replace('\n', ' ')).Append('\t').Append(text.Font ?? "").Append('\t')
                .Append(text.FontSizePx.Value.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture))
                .Append('\t').AppendLine(string.Concat(new[] { text.Color.X, text.Color.Y, text.Color.Z, text.Color.W }
                    .Select(channel => ((int)MathF.Round(channel * 255)).ToString("x2"))));
        }

        File.WriteAllText(file, builder.ToString());
        App.Log.Information("[Probe] dumped {Count} lines to {File}", builder.Length, file);
    }

    /// <summary>Every element under the root: depth, tag, classes, box, and whether it shows. For layout checks.</summary>
    private static void Tree(string file)
    {
        var builder = new StringBuilder();

        void Walk(UIElement element, int depth)
        {
            var box = element.Computed;
            builder.Append(' ', depth * 2).Append(element.Tag).Append(' ').Append(string.Join('.', element.Classes))
                .Append(FormattableString.Invariant($" [{box.AbsoluteX:0.##},{box.AbsoluteY:0.##} {box.Width:0.##}x{box.Height:0.##}]"))
                .Append(element.Visible ? "" : " hidden").Append(element.Opacity < 1 ? $" a={element.Opacity:F2}" : "")
                .Append(element is Label label ? $" \"{label.Value.ToString()}\"" : "")
                .Append(element is Sundex.Components.Panels.Image image ? $" src={image.Src}" : "")
                .AppendLine();
            if (element is Panel panel)
                foreach (var child in panel.Children)
                    Walk(child, depth + 1);
        }

        if (Root != null) Walk(Root, 0);
        File.WriteAllText(file, builder.ToString());
        App.Log.Information("[Probe] tree written to {File}", file);
    }

    private static void Memory(string label)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        int elements = 0, labels = 0, images = 0;

        void Count(UIElement element)
        {
            elements++;
            if (element is Label) labels++;
            if (element is Sundex.Components.Panels.Image) images++;
            if (element is Panel panel)
                foreach (var child in panel.Children)
                    Count(child);
        }

        if (Root != null) Count(Root);
        App.Log.Information(
            "[Probe] [Mem] {Label}: managed {Managed:F1} MB, fragmentation {Fragmented:F1} MB, working set {Set:F0} MB, gen2 {Gen2}, elements {Elements}, labels {Labels}, images {Images}, timers {Timers}, tickers {Tickers}",
            label, GC.GetTotalMemory(false) / 1048576.0, GC.GetGCMemoryInfo().FragmentedBytes / 1048576.0,
            System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576.0, GC.CollectionCount(2), elements, labels, images,
            Frame.TimerCount, Frame.TickerCount);
    }
}

/// <summary>The findings' measurements: a frame's phases, scrolling, and an element's cost at scale.</summary>
public static class Perf
{
    private static readonly List<double> Pumps = [], Flushes = [], Layouts = [], Renders = [];

    /// <summary>The app's sheets by path, for the bench's elements.</summary>
    public static Func<string, Sundex.Style.DSL.StyleSheet>? Sheet { get; set; }

    /// <summary>The scene's layout pass; the pump and flush that ran just before it are read from the frame.</summary>
    public static void Layout(double milliseconds)
    {
        Pumps.Add(Frame.LastPumpMs);
        Flushes.Add(Frame.LastFlushMs);
        Layouts.Add(milliseconds);
    }

    public static void Render(double milliseconds) => Renders.Add(milliseconds);

    public static void Reset()
    {
        Pumps.Clear();
        Flushes.Clear();
        Layouts.Clear();
        Renders.Clear();
        App.Log.Information("[Probe] perf reset");
    }

    private static string Line(List<double> values)
    {
        if (values.Count == 0) return "-";
        var sorted = values.Order().ToList();
        return $"avg {values.Average():F2} p95 {sorted[(int)(sorted.Count * 0.95)]:F2} max {sorted[^1]:F1}";
    }

    public static void Report(string label) =>
        App.Log.Information("[Probe] [Perf] {Label}: frames {Frames} | pump {Pump} | flush {Flush} | layout {Layout} | render {Render} | total flush {Total:F0} ms",
            label, Layouts.Count, Line(Pumps), Line(Flushes), Line(Layouts), Line(Renders), Flushes.Sum());

    /// <summary>Scrolls the tallest scroller up and down for this many frames, 24 px a frame, as a held wheel would.</summary>
    public static void ScrollRun(int frames)
    {
        FlexPanel? scroller = null;

        void Find(UIElement element)
        {
            if (element is FlexPanel { ScrollsY: true, MaxScrollY: > 0 } panel && (scroller == null || panel.MaxScrollY > scroller.MaxScrollY))
                scroller = panel;
            if (element is Panel parent)
                foreach (var child in parent.Children)
                    Find(child);
        }

        if (Probe.Root != null) Find(Probe.Root);
        if (scroller == null)
        {
            App.Log.Information("[Probe] scrollrun done: nothing scrolls");
            return;
        }

        var step = 24f;
        var left = frames;
        Frame.Tick(() =>
        {
            if (--left <= 0)
            {
                App.Log.Information("[Probe] scrollrun done over {Max:F0} px", scroller.MaxScrollY);
                return false;
            }

            if (scroller.ScrollY + step > scroller.MaxScrollY || scroller.ScrollY + step < 0) step = -step;
            scroller.ScrollY += step;
            return true;
        });
    }

    /// <summary>
    ///     Stock elements with the app's classes at growing counts, built off to the side: the port's
    ///     table had the same two rows, Label and FlexPanel, against its own widgets.
    /// </summary>
    public static void Bench()
    {
        if (Probe.Root is not { } root || Sheet is not { } load) return;
        var context = root.Context;
        var sheet = load("Markup/Rows/Rows.snx.ss");
        foreach (var kind in new[] { "label", "flex" })
        foreach (var count in new[] { 250, 1000, 4000 })
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var column = new FlexPanel(context) { Direction = Sundex.Components.Abstractions.LayoutDirection.Vertical };
            for (var index = 0; index < count; index++)
                column.AddChild(kind == "label"
                    ? new Label(context, $"Row number {index}") { Classes = { "row-name" } }
                    : new FlexPanel(context) { Classes = { "song-row" } });
            var build = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            column.ApplyStyleSheet(sheet);
            var style = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            column.Width = 800;
            column.Layout();
            var layout = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            column.DrawTo(context);
            var queue = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            column.StopRendering();
            var stop = clock.Elapsed.TotalMilliseconds;

            clock.Restart();
            column.Dispose();
            var dispose = clock.Elapsed.TotalMilliseconds;

            App.Log.Information("[Bench] {Kind} n={Count} build {Build:F1} style {Style:F1} layout {Layout:F1} queue {Queue:F1} stop {Stop:F1} dispose {Dispose:F1} ms",
                kind, count, build, style, layout, queue, stop, dispose);
        }

        App.Log.Information("[Probe] bench done");
    }
}
#endif
