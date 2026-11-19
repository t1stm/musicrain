// The file-based routes of src/routes/(app), as one table. A navigation rebuilds the page; inside
// /settings and /admin it rebuilds only the section's content, whose layout stays up.
var section = Computed(() =>
{
    var path = Router.Path;
    return path.StartsWith("/admin") ? "/admin" : path.StartsWith("/settings") ? "/settings" : path;
});
Effect(() =>
{
    _ = section.Value;
    App.Log.Debug("[Nav] {Url}", Untrack(() => Router.Url.Peek));
});
