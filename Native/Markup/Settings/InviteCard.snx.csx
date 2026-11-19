// The code, its QR and a water clock that drains over its 15 minutes.
var now = State(DateTime.UtcNow);
var copied = State(false);
var invite = Computed(() => Friends.CurrentInvite.Value);
var left = Computed(() =>
{
    _ = now.Value;
    return invite.Value is { } current ? Friends.SecondsLeft(current.ExpiresUtc) : 0;
});
var expired = Computed(() => invite.Value != null && left.Value <= 0);
var ended = Computed(() => Friends.Ended.Value && !expired.Value);
var done = Computed(() => expired.Value || ended.Value);
var standing = Computed(() => done.Value ? 0 : (int)Math.Ceiling(left.Value / 60));

Frame.Every(1000, () =>
{
    if (!done.Peek) now.Value = DateTime.UtcNow;
});
Frame.Every(5000, () =>
{
    if (!done.Peek) Async.Run(Friends.PollInvite);
});

void NewCode() => Async.Run(async () =>
{
    copied.Value = false;
    await Friends.OpenInvite();
    now.Value = DateTime.UtcNow;
});

void Copy()
{
    App.Game.ClipboardString = Friends.InviteLink(invite.Peek!.Code);
    copied.Value = true;
}
