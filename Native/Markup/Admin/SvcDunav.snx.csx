var serviceName = name;
var cards = Computed(() =>
{
    var data = snapshot;
    var max = data.Number("maxBytes");
    return new List<AdminModel.Card>
    {
        new(data.Count("count"), "entries"),
        new(Lib.Bytes(data.Number("totalBytes")), $"of {Lib.Bytes(max)}", max > 0 ? data.Number("totalBytes") / max * 100 : 0),
        new($"{data.Number("retentionMinutes"):0}m", "retention")
    };
});
var entries = Computed(() => snapshot.Items("entries"));
