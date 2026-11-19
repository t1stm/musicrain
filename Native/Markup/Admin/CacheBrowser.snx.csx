// CacheBrowser.svelte: a service's table, a page at a time, searched on the server. What a row
// shows is the use's slot: the browser hands it the rows.
const int pageSize = 100;
var targetName = target;
var name = table;
var browse = AdminModel.BrowseOf(targetName, name);
var ticket = 0;

void Load()
{
    var mine = ++ticket;
    var parameters = new List<KeyValuePair<string, string>> { AdminModel.Pair("q", browse.Query.Peek), AdminModel.Pair("offset", browse.Offset.Peek), AdminModel.Pair("take", pageSize) };
    if (browse.Top.Peek != null) parameters.Add(AdminModel.Pair("top", browse.Top.Peek));
    if (browse.Filtered.Peek && filter != null) parameters.Add(AdminModel.Pair(filter, "true"));

    Async.Run(async () =>
    {
        try
        {
            var answer = await AdminApi.Read<System.Text.Json.JsonElement>(targetName, name, parameters);
            if (mine != ticket) return;
            var page = new JsonView(answer);
            // A delete can empty the last page under you; show the one before it instead.
            if (page.Items("rows").Count == 0 && page.Number("offset") > 0)
            {
                browse.Offset.Value = Lib.Pager((int)page.Number("total"), 0, (int)page.Number("take")).Last;
                Load();
                return;
            }

            browse.Page.Value = page;
            browse.Error.Value = "";
            browse.Top.Value = page.Text("top");
            browse.Offset.Value = (int)page.Number("offset");
        }
        catch (Exception exception) when (exception is AudioApiError or HttpRequestException or System.Text.Json.JsonException)
        {
            if (mine == ticket) browse.Error.Value = exception is AudioApiError ? exception.Message : "Could not read the table.";
        }
    });
}

Effect(() =>
{
    _ = Fleet.Actions.Value;
    Untrack(Load);
});

void Search()
{
    browse.Query.Value = browse.Draft.Peek.Trim();
    browse.Offset.Value = 0;
    browse.Top.Value = null;
    Load();
}

void GoTo(int offset)
{
    browse.Offset.Value = offset;
    Load();
}

void Filter(bool on)
{
    browse.Filtered.Value = on;
    browse.Offset.Value = 0;
    browse.Top.Value = null;
    Load();
}

var at = Computed(() => browse.Page.Value is { } page ? Lib.Pager((int)page.Number("total"), (int)page.Number("offset"), (int)page.Number("take")) : default);
var rows = Computed(() => browse.Page.Value?.Items("rows") ?? []);
Rows = rows;
