var naming = State(false);
var draft = State("");
var landed = State<(string Id, bool Added)?>(null);
var item = track;

void Answer(string id, bool added)
{
    landed.Value = (id, added);
    Frame.After(1100, done);
}

void Create()
{
    var name = draft.Peek.Trim();
    if (name == "") return;
    Async.Run(async () =>
    {
        var made = await PlaylistStore.Save(new PlaylistEdit { Name = name, Tracks = [Lib.ToSnapshot(item)] });
        if (made == null) return;
        naming.Value = false;
        draft.Value = "";
        Answer(made.Id, true);
    });
}

void AddTo(PlaylistSummary playlist) => Async.Run(async () =>
{
    var added = await PlaylistStore.Add(playlist.Id, item);
    if (added != null) Answer(playlist.Id, added.Value);
});

void StartNaming() => naming.Value = true;
