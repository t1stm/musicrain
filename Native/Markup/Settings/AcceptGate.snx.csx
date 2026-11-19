// Somebody's friend code, opened from their link: who it is, and accepting it.
var peek = State<InvitePeek?>(null);
var invalid = State(false);
Effect(() =>
{
    var asked = code;
    Untrack(() =>
    {
        peek.Value = null;
        invalid.Value = false;
    });
    if (asked == null) return;
    var live = true;
    OnCleanup(() => live = false);
    Async.Run(async () =>
    {
        try
        {
            var found = await Accounts.PeekInvite(asked);
            if (live) peek.Value = found;
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
        {
            if (live) invalid.Value = true;
        }
    });
});
var open = Computed(() => code != null && (peek.Value != null || invalid.Value));
