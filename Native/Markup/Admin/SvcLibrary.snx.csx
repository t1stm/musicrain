var serviceName = name;
var library = new LibraryModel(serviceName);
var cards = Computed(() => new List<AdminModel.Card>
{
    new(snapshot.Count("songs"), "songs"), new(snapshot.Count("folders"), "folders"), new(snapshot.Count("withoutAlbum"), "no album"), new(snapshot.Count("withoutArtist"), "no artist")
});
var count = Computed(() => library.Picked.Value.Count);
