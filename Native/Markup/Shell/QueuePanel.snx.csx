// components/queue: now playing, next up (drag to reorder), what's played, and saving it all.
var shown = State(Lib.Step);
var showPlayed = State(false);
var naming = State(false);
var draft = State("");
var saved = State<(string Id, string Name)?>(null);
Router.CloseOnBack(() => naming.Value, () => naming.Value = false);

var items = Queue.Items;
var at = Queue.CurrentIndex;
var current = Computed(() => at.Value < items.Value.Count ? items.Value[at.Value] : null);
var nextCount = Computed(() => Math.Max(0, items.Value.Count - at.Value - 1));
var next = Computed(() =>
{
    var keys = Lib.KeysOf(items.Value);
    return items.Value.Skip(at.Value + 1).Take(shown.Value)
        .Select((item, offset) => (Item: item, Offset: offset, Key: keys[at.Value + offset + 1])).ToList();
});
var played = Computed(() => items.Value.Take(at.Value).Select((item, index) => (Item: item, Number: index + 1)).ToList());
var remaining = Computed(() => Lib.TimeString(Math.Max(Current.LengthSeconds.Value - AudioState.CurrentSeconds.Value, 0) +
                                             items.Value.Skip(at.Value + 1).Sum(item => Lib.SpanSeconds(item.Duration))));
var progress = Computed(() => LiteralOrComputable.Percent((float)(Current.LengthSeconds.Value > 0
    ? Math.Min(AudioState.CurrentSeconds.Value / Current.LengthSeconds.Value * 100, 100) : 0)));

void Move(int from, int to) => Queue.Move(at.Peek + 1 + from, at.Peek + 1 + to);

void StartNaming()
{
    saved.Value = null;
    naming.Value = true;
    draft.Value = $"Queue · {DateTime.Now:d MMM}";
}

void Save()
{
    var name = draft.Peek.Trim();
    if (name == "") return;
    Async.Run(async () =>
    {
        var made = await PlaylistStore.Save(new PlaylistEdit { Name = name, Tracks = items.Peek.Select(Lib.ToSnapshot).ToList() });
        if (made == null) return;
        saved.Value = (made.Id, made.Name);
        naming.Value = false;
    });
}

// lib/paging's nearEnd: more rows when the list scrolls close to its end.
FlexPanel list = null!;
void NearEnd()
{
    if (list.MaxScrollY - list.ScrollY > 1200 || shown.Peek >= nextCount.Peek) return;
    Frame.Post(() => shown.Value += Lib.Step);
}
