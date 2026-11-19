var phone = Computed(() => !Context.Viewport.Small.Value);
var size = Computed(() => phone.Value ? 44f : 28f);
var lyricsOpen = Computed(() => LyricsState.Open);
