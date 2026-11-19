var player = Context.Player;
var viewport = Context.Viewport;
var phone = Computed(() => !viewport.Small.Value);
var lyricsOn = Computed(() => LyricsState.Shown);
var docked = Computed(() => player.Dock.Value != null);
var cover = Computed(() => CoverSize(phone.Value, lyricsOn.Value, docked.Value, viewport.Width.Value, viewport.Height.Value));
// phone + lyrics, phone, lyrics beside the record, or the record alone.
var shape = Computed(() => phone.Value ? lyricsOn.Value ? 0 : 1 : lyricsOn.Value ? 2 : 3);

// In: the rise from the bar's edge. A view transition has no counterpart, so the shape slides up.
var rise = State((float)viewport.Height.Peek);
Ease.To(320, progress => rise.Value = (float)(1 - progress) * viewport.Height.Peek);

static float CoverSize(bool phone, bool lyricsOn, bool docked, int width, int height)
{
    if (phone) return lyricsOn ? Math.Min(.38f * width, .20f * height) : Math.Min(.78f * width, .44f * height);
    if (lyricsOn && docked) return Math.Min(.22f * height, .18f * width);
    if (docked) return Math.Min(.40f * height, .26f * width);
    if (lyricsOn) return Math.Min(.34f * height, .26f * width);
    return Math.Min(.46f * height, .40f * width);
}
