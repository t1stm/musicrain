var serviceName = name;
var cards = Computed(() =>
{
    var data = snapshot;
    var max = data.Number("maxBytes");
    return new List<AdminModel.Card>
    {
        new(data.Count("results"), "tracks"), new(data.Count("count"), "downloaded"),
        new(Lib.Bytes(data.Number("totalBytes")), $"of {Lib.Bytes(max)}", max > 0 ? data.Number("totalBytes") / max * 100 : 0),
        new(data.Flag("canDownload") ? "yes" : "no", "can download")
    };
});
