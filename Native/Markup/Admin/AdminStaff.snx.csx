App.SetTitle("Staff · Admin · musicrain");
var list = State<StaffList?>(null);
var failure = State("");
var drafts = State(new Dictionary<string, List<string>>());
var notes = State(new Dictionary<string, (string Text, bool Failed)>());
var saving = State<string?>(null);
var confirming = State<string?>(null);
var removed = State("");
var typed = State("");
var adding = State(false);
var added = State<(string Text, bool Failed)?>(null);

Router.CloseOnBack(() => confirming.Value != null, () => confirming.Value = null);

static string Message(Exception exception) => exception is AudioApiError ? exception.Message : "Could not reach the audio service.";

void Load() => Async.Run(async () =>
{
    failure.Value = "";
    try
    {
        list.Value = await Staff.List();
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        failure.Value = Message(exception);
    }
});

Effect(() =>
{
    if (Account.IsOwner) Untrack(Load);
});

static bool Same(string first, string? second) => string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
List<string> Shown(StaffMember member) => drafts.Value.GetValueOrDefault(member.Username) ?? member.Permissions;
bool Pending(StaffMember member, string permission) => Shown(member).Contains(permission) != member.Permissions.Contains(permission);
bool IsDirty(StaffMember member) => list.Value?.Permissions.Any(permission => Pending(member, permission.Name)) == true;

void Toggle(StaffMember member, string permission)
{
    var now = Untrack(() => Shown(member));
    var next = now.Contains(permission) ? now.Where(held => held != permission).ToList() : [.. now, permission];
    drafts.Value = new(drafts.Peek) { [member.Username] = next };
    var without = new Dictionary<string, (string Text, bool Failed)>(notes.Peek);
    without.Remove(member.Username);
    notes.Value = without;
}

void Replace(StaffMember saved)
{
    var current = list.Peek!;
    list.Value = new StaffList { Permissions = current.Permissions, KeyWaiting = current.KeyWaiting, Staff = current.Staff.Select(member => Same(member.Username, saved.Username) ? saved : member).ToList() };
}

void Say(string who, string text, bool failed) => notes.Value = new(notes.Peek) { [who] = (text, failed) };

void Save(StaffMember member) => Async.Run(async () =>
{
    saving.Value = member.Username;
    try
    {
        var saved = await Staff.Grant(member.Username, Untrack(() => Shown(member)));
        var rest = new Dictionary<string, List<string>>(drafts.Peek);
        rest.Remove(member.Username);
        drafts.Value = rest;
        Replace(saved);
        Say(saved.Username, "Saved.", false);
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        Say(member.Username, Message(exception), true);
    }
    finally
    {
        saving.Value = null;
    }
});

void Remove(StaffMember member) => Async.Run(async () =>
{
    confirming.Value = null;
    try
    {
        await Staff.Demote(member.Username);
        var current = list.Peek!;
        list.Value = new StaffList { Permissions = current.Permissions, KeyWaiting = current.KeyWaiting, Staff = current.Staff.Where(other => other != member).ToList() };
        removed.Value = $"{member.Username} is no longer on the staff.";
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        Say(member.Username, Message(exception), true);
    }
});

void Promote() => Async.Run(async () =>
{
    var name = typed.Peek.Trim();
    if (name == "" || list.Peek is not { } current) return;
    if (current.Staff.FirstOrDefault(member => Same(member.Username, name)) is { } already)
    {
        added.Value = ($"{already.Username} is already on the staff.", true);
        return;
    }

    adding.Value = true;
    try
    {
        var saved = await Staff.Grant(name, []);
        list.Value = new StaffList { Permissions = current.Permissions, KeyWaiting = current.KeyWaiting, Staff = [.. current.Staff, saved] };
        typed.Value = "";
        added.Value = ($"{saved.Username} is an admin now. Light the pads for what they may change, then save.", false);
    }
    catch (Exception exception) when (exception is AudioApiError or HttpRequestException)
    {
        added.Value = (Message(exception), true);
    }
    finally
    {
        adding.Value = false;
    }
});

string Role(StaffMember member) => member.Role == "owner" ? "Owner, every permission" : member.Permissions.Count > 0 ? "Admin" : "Admin, can only look";
bool On(StaffMember member, string permission) => member.Role == "owner" || Shown(member).Contains(permission);
