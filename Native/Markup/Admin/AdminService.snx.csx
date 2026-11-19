var name = Computed(() => Router.Query("name"));
Effect(() => App.SetTitle($"{name.Value} · Admin · musicrain"));
var tab = State("state");
var service = Computed(() => Fleet.Service(name.Value));
var snapshot = Computed(() => service.Value?.Snapshot is { } element ? new JsonView(element) : AdminModel.EmptySnapshot);
var shape = Computed(() => Fleet.Latest.Value == null ? "loading" : service.Value == null ? "none" : !service.Value.Up ? "down" : "up");
var kind = Computed(() => AdminModel.ShortName(name.Value));
var refreshed = Computed(() => DateTimeOffset.TryParse(Fleet.Latest.Value?.At, out var at) ? at.LocalDateTime.ToString("T") : "");
