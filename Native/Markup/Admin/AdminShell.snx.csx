var stop = Fleet.Start();
Scope!.OnDispose(stop);

var path = Computed(() => Router.Path);
var index = Computed(() => path.Value == "/admin");
var live = Computed(() => path.Value == "/admin/live");
var wide = Context.Viewport.Small;
var services = Computed(() => (Fleet.Latest.Value?.Services ?? []).Select(service => new AdminModel.ServiceRow(service.Name, service.Up, service.Up ? AdminModel.Headline(service) : "down")).ToList());

(string Href, string Label, bool Wide, Func<bool> Shown)[] links =
[
    ("/admin", "Overview", true, () => true),
    ("/admin/live", "Live activity", false, () => true),
    ("/admin/audit", "Audit", false, () => true),
    ("/admin/staff", "Staff", false, () => Account.IsOwner),
    ("/studio", "Lyrics studio", false, () => Account.Can("studio"))
];

bool Current(AdminModel.ServiceRow service) => path.Value == "/admin/service" && Router.Query("name") == service.Name;

void Up()
{
    if (Router.Previous == "/admin") Router.Back();
    else Router.Goto("/admin");
}
