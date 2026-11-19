// components/player: one shape at a time. The audio engine isn't in the tree, so a shape is
// simply a rebuild.
var player = Context.Player;
var viewport = Context.Viewport;
Router.CloseOnBack(() => player.Full.Value, () => player.Full.Value = false);
Router.CloseOnBack(() => player.QualityOpen.Value, () => player.QualityOpen.Value = false);

// A link opened from the full shape opens under it: it folds away so the page is what you see.
var firstUrl = true;
Effect(() =>
{
    _ = Router.Url.Value;
    if (firstUrl)
    {
        firstUrl = false;
        return;
    }

    if (Untrack(() => player.Full.Value)) player.Full.Value = false;
});
