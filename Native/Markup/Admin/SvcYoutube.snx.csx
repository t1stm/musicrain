var cards = Computed(() => new List<AdminModel.Card>
{
    new(snapshot.Count("results"), "cached results"), new(snapshot.Count("downloads"), "downloaded"), new(Lib.Bytes(snapshot.Number("downloadBytes")), "of webm")
});
