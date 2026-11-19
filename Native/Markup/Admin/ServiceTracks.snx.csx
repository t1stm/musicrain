// A download service's tracks: what's cached, what's downloaded, and the moves on each.
var serviceName = name;
CacheBrowser browser = null!;
var library = Computed(() => Fleet.LibraryTarget);
