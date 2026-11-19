// <select>, on Sundex's DropdownMenu, opened in the overlay so nothing clips it.
Button button = null!;
var shown = Computed(() =>
{
    var current = value;
    foreach (var (optionValue, label) in options)
        if (optionValue == current)
            return label;
    return options.Count == 0 ? empty : current;
});

void Open()
{
    if (disabled || options.Count == 0 || Ui.OverlayHost is not { } host) return;
    var menu = DropdownMenu.Below(button);
    foreach (var (optionValue, label) in options)
    {
        var picked = optionValue;
        menu.AddItem(label, () => this.picked(picked));
    }

    menu.ApplyStyleSheet(LoadStyleSheet("Markup/Shared/Shared.snx.ss"));
    host.AddChild(menu);
}
