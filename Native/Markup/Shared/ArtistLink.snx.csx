// One link per performer, joined the way the credit reads.
var names = Computed(() => Lib.SplitArtists(artist));
void Open(string name) => Router.Goto($"/artist?term={Url.Escape(name)}");
