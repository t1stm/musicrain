// SearchRow.svelte. A mouse never swipes, so the swipe's moves are the menu's rows.
var item = origin != null ? result with { Origin = origin } : result;
var seconds = Lib.SpanSeconds(item.Duration);
var duration = Lib.TimeString(seconds);
var isLong = seconds > 15 * 60;
var source = Lib.SourceOf(item.Id);
Button row = null!;

void Menu() => Context.Menu.Track(item, row);
void OpenAlbum() => Router.Goto($"/album?artist={Url.Escape(Lib.HeroArtist(item.Artist))}&album={Url.Escape(item.Album ?? "")}");
