// routes/(app)/playlist/+page.svelte. A new id is a new page: the host rebuilds it per path,
// so this follows the query itself.
var id = Computed(() => Router.Query("id"));
// One model at a time, as a keyed list: a new model's key rebuilds the body, which reads the
// model it was built with. An <if> on "is there a model" would keep the old body, and its edits
// and Delete would go to the old id.
var shown = State<List<PlaylistModel>>([]);
Effect(() =>
{
    var current = id.Value;
    Untrack(() => shown.Value = [new PlaylistModel(current)]);
});
