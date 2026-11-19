var serviceName = name;
var cards = Computed(() => new List<AdminModel.Card> { new(snapshot.Count("results"), "remembered tracks"), new(snapshot.Count("searchLimit"), "hits per search") });
CacheBrowser browser = null!;
