var phone = Computed(() => !Context.Viewport.Small.Value);
void OpenAlbum() =>
    Router.Goto($"/album?artist={Url.Escape(Lib.HeroArtist(Current.Artist.Peek))}&album={Url.Escape(Current.Album.Peek)}");
