// browse/FolderRow.svelte. Every open folder is a layer: back walks out of the tree a level at a time.
var entry = folder;
var open = State(false);
var level = State<BrowseLevel?>(null);
var loading = State(false);
var failed = State(false);
Router.CloseOnBack(() => open.Value, () => open.Value = false);
Button head = null!;

async Task Load()
{
    loading.Value = true;
    failed.Value = false;
    try
    {
        level.Value = await Songs.Browse(entry.Path);
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException or TaskCanceledException)
    {
        failed.Value = true;
    }
    finally
    {
        loading.Value = false;
    }
}

void Toggle()
{
    open.Value = !open.Peek;
    if (open.Peek && level.Peek == null && !loading.Peek) Async.Run(Load);
}

void Menu() => Context.Menu.Folder(entry, head);
var origin = new Origin("browse", entry.Path);
