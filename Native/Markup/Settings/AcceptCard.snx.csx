var now = State(DateTime.UtcNow);
var busy = State(false);
Frame.Every(1000, () => now.Value = DateTime.UtcNow);
var left = Computed(() =>
{
    _ = now.Value;
    return peek is { } invite ? Friends.SecondsLeft(invite.ExpiresUtc) : 0;
});
var gone = Computed(() => invalid || (peek != null && left.Value <= 0));
var own = Computed(() => peek != null && peek.Username == Account.Username.Value);
var minutes = Computed(() => Math.Max(1, (int)Math.Ceiling(left.Value / 60)));
var standing = Computed(() => gone.Value ? 0 : (int)Math.Ceiling(left.Value / 60));
var inviteCode = code;
var back = Url.Escape($"/settings/friends?code={inviteCode}");

void Accept() => Async.Run(async () =>
{
    busy.Value = true;
    var answer = await Friends.Accept(inviteCode);
    busy.Value = false;
    if (answer != null) accepted(answer);
});

void SignIn()
{
    close();
    Router.Goto($"/settings/account?next={back}");
}

// Which card: expired, signed out, own code, or the question.
var shape = Computed(() => gone.Value ? 0 : peek == null ? -1 : !Account.SignedIn ? 1 : own.Value ? 2 : 3);
