using Sundex.Components.Abstractions;
using Sundex.Components.Attributes;
using Sundex.Components.FileSelector;
using Sundex.Components.Panels;

namespace Musicrain.UI;

/// <summary>
///     A browser's file input for an image: Sundex's own file picker, which brings its own rules
///     and takes the keyboard while it is up.
/// </summary>
[MarkupTag("cover-picker")]
public sealed class CoverPicker : FlexPanel
{
    private readonly FileSelection _picker;

    public CoverPicker(UIContext context) : base(context)
    {
        _picker = new FileSelection(context, null, null, "Use this image", null, "Choose a cover")
        {
            ID = "file-dialog",
            Padding = 16,
            BorderRadius = 8
        };
        _picker.OnCancel = _ => OnCancel?.Invoke();
        _picker.OnSelect = _ =>
        {
            if (_picker.SelectedPath is { } path) OnPicked?.Invoke(path);
        };
        AddChild(_picker);
    }

    public Action<string>? OnPicked { get; set; }
    public Action? OnCancel { get; set; }
}
