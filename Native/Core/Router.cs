using Sundex.Reactive;
using System.Web;

namespace Musicrain.Core;

/// <summary>
///     SvelteKit's router and the app's one back handler (backWatcher.svelte.ts). Sundex scenes have
///     no routing, so this keeps a history list of URLs. An open layer is an entry too: back,
///     Escape and the mouse's back button close the innermost one before they leave the page.
/// </summary>
public static class Router
{
    private static readonly List<Entry> Entries = [new("/", null)];
    private static int _index;
    private static readonly List<Layer> Layers = [];

    public static readonly State<string> Url = new("/");

    public static string Path => Url.Value.Split('?')[0];

    public static string Query(string name)
    {
        var at = Url.Value.IndexOf('?');
        return at < 0 ? "" : HttpUtility.ParseQueryString(Url.Value[(at + 1)..])[name] ?? "";
    }

    public static bool Has(string name) => Query(name) != "";

    public static object? State => Entries[_index].State;

    /// <summary>The URL navigated from, for pages that step back rather than push.</summary>
    public static string? Previous { get; private set; }

    public static void Goto(string url, bool replace = false, object? state = null)
    {
        DropLayers();
        Previous = Entries[_index].Url;
        if (replace)
        {
            Entries[_index] = new Entry(url, state);
        }
        else
        {
            Entries.RemoveRange(_index + 1, Entries.Count - _index - 1);
            Entries.Add(new Entry(url, state));
            _index++;
        }

        Url.Value = url;
    }

    /// <summary><c>pushState</c>: same page, a new entry to come back to.</summary>
    public static void PushState(object? state) => Goto(Entries[_index].Url, false, state);

    public static void ReplaceState(object? state) => Entries[_index] = new Entry(Entries[_index].Url, state);

    /// <summary>
    ///     Closes the innermost layer, or steps back a page. True when there was something to do.
    /// </summary>
    public static bool Back()
    {
        for (var index = Layers.Count - 1; index >= 0; index--)
        {
            if (!Layers[index].IsOpen()) continue;
            Layers[index].Close();
            return true;
        }

        if (_index == 0) return false;
        Previous = Entries[_index].Url;
        _index--;
        Url.Value = Entries[_index].Url;
        StateChanged?.Invoke();
        return true;
    }

    /// <summary>Closes the innermost layer only: what Escape does on a page with nothing else to leave.</summary>
    public static bool CloseLayer()
    {
        for (var index = Layers.Count - 1; index >= 0; index--)
        {
            if (!Layers[index].IsOpen()) continue;
            Layers[index].Close();
            return true;
        }

        return false;
    }

    public static event Action? StateChanged;

    /// <summary><c>closeOnBack</c>. Ends with the current scope. Registration order is the stack's order.</summary>
    public static void CloseOnBack(Func<bool> isOpen, Action close)
    {
        var layer = new Layer(() => Rx.Untrack(isOpen), close);
        Layers.Add(layer);
        Scope.Current?.OnDispose(() => Layers.Remove(layer));
    }

    private static void DropLayers()
    {
        // ponytail: every layer the app has is a child of a page or of the shell, and following a
        // link from inside one closes it through its owner. Nothing to do here but say so.
    }

    private sealed record Entry(string Url, object? State);

    private sealed record Layer(Func<bool> IsOpen, Action Close);
}

public static class Url
{
    public static string Escape(string value) => Uri.EscapeDataString(value);
}
