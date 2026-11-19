App.SetTitle("Playback · Settings · musicrain");
var confirming = State(false);
var clearing = State(false);
var cleared = State("");
var codecs = Quality.Codecs.Select(codec => (codec, codec)).ToList();

static LiteralOrComputable BarHeight(int kbps) => LiteralOrComputable.Percent(20 + (float)(80 * Math.Log(kbps / 32d) / Math.Log(10)));

void Clear() => Async.Run(async () =>
{
    clearing.Value = true;
    try
    {
        var deleted = await HistoryApi.Clear(Account.Token.Peek);
        cleared.Value = deleted == 1 ? "Cleared 1 play." : $"Cleared {deleted} plays.";
        confirming.Value = false;
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        if (exception is AudioApiError api) Account.Reject(api.Status);
        cleared.Value = "Could not reach the history service. Try again shortly.";
    }
    finally
    {
        clearing.Value = false;
    }
});

void AskToClear()
{
    confirming.Value = true;
    cleared.Value = "";
}
