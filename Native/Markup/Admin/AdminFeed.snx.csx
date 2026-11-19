var rowLimit = limit;
var lines = Computed(() => rowLimit > 0 ? Fleet.Feed.Value.Take(rowLimit).ToList() : Fleet.Feed.Value);
