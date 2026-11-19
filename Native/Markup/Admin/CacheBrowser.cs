using Musicrain.Logic;
using Sundex.Reactive;

namespace Musicrain.Markup;

/// <summary>The rows a cache browser has loaded, for the table its use puts in its slot.</summary>
public partial class CacheBrowser
{
    public Computed<List<JsonView>> Rows { get; private set; } = null!;
}
