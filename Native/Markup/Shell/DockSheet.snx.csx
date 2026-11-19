// The queue and chat sheet: a modal on a phone, a dock beside the page from sm up.
var player = Context.Player;
var viewport = Context.Viewport;
var phone = Computed(() => !viewport.Small.Value);
Router.CloseOnBack(() => player.Dock.Value != null, () => player.Dock.Value = null);

// Below the session strip when there is one.
LiteralOrComputable Top() => phone.Value ? LiteralOrComputable.AutoSize : RoomSession.InRoom ? 108 : 64;
