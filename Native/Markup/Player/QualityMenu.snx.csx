// Opens over everything, above the chip, with a light dismiss: a shade under it that only takes clicks.
var player = Context.Player;
var viewport = Context.Viewport;
var anchor = player.QualityAnchor;
void Close() => player.QualityOpen.Value = false;
