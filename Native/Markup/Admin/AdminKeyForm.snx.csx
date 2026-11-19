var typed = State("");
var busy = State(false);
var error = State("");
var key = Computed(() => string.Concat(typed.Value.Where(character => !char.IsWhiteSpace(character))));
Effect(() =>
{
    _ = typed.Value;
    Untrack(() => error.Value = "");
});

void Submit() => Async.Run(async () =>
{
    if (key.Peek == "" || busy.Peek) return;
    busy.Value = true;
    error.Value = "";
    try
    {
        await Staff.Claim(key.Peek);
        typed.Value = "";
        await Account.Refresh();
    }
    catch (AudioApiError exception)
    {
        error.Value = exception.Message;
    }
    catch (HttpRequestException)
    {
        error.Value = "Could not reach the audio service.";
    }
    finally
    {
        busy.Value = false;
    }
});
