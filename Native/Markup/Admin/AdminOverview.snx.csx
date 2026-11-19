App.SetTitle("Admin · musicrain");
var cards = Computed(() => (Fleet.Latest.Value?.Services ?? [])
    .Select(service => new AdminModel.ServiceCard(service.Name, service.Up, service.Permission, AdminModel.Headline(service), service.Error)).ToList());
var columns = Computed(() => Context.Viewport.Width.Value >= 1280 ? 3 : Context.Viewport.Small.Value ? 2 : 1);
var permissions = Computed(() => Account.Permissions.Value.Select((permission, index) => (Name: permission, First: index == 0)).ToList());
