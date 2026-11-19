App.SetTitle("Account · Settings · musicrain");

// Sent here to sign in on the way to something else goes back to it once signed in.
Effect(() =>
{
    var next = Router.Query("next");
    if (Account.SignedIn && next.StartsWith('/') && !next.StartsWith("//") && !next.StartsWith("/\\")) Router.Goto(next, true);
});

var accountName = State("");
var accountPassword = State("");
var notes = State(new Dictionary<string, (string Text, bool Failed)>());
var newName = State("");
var renamePassword = State("");
var currentPassword = State("");
var nextPassword = State("");
var deletePassword = State("");
var deleted = State(false);

void SignIn(bool create) => Async.Run(async () =>
{
    deleted.Value = false;
    if (create) await Account.SignUp(accountName.Peek, accountPassword.Peek);
    else await Account.SignIn(accountName.Peek, accountPassword.Peek);
    accountPassword.Value = "";
});

void Say(string form, string text, bool failed) => notes.Value = new(notes.Peek) { [form] = (text, failed) };
(string Text, bool Failed)? Note(string form) => notes.Value.TryGetValue(form, out var note) ? note : null;

void Everywhere() => Async.Run(async () =>
{
    var (revoked, error) = await Account.SignOutEverywhere();
    if (error != null) Say("everywhere", error, true);
    else Say("everywhere", revoked == 0 ? "No other devices were signed in." : $"Signed out {revoked} other {(revoked == 1 ? "device" : "devices")}.", false);
});

void Rename() => Async.Run(async () =>
{
    var (_, error) = await Account.Rename(newName.Peek, renamePassword.Peek);
    Say("rename", error ?? "Username changed.", error != null);
    if (error == null) newName.Value = "";
    renamePassword.Value = "";
});

void ChangePassword() => Async.Run(async () =>
{
    var (_, error) = await Account.ChangePassword(currentPassword.Peek, nextPassword.Peek);
    Say("password", error ?? "Password changed. Your other devices are signed out.", error != null);
    currentPassword.Value = nextPassword.Value = "";
});

void Delete() => Async.Run(async () =>
{
    var (_, error) = await Account.DeleteAccount(deletePassword.Peek);
    deletePassword.Value = "";
    if (error != null) Say("delete", error, true);
    else deleted.Value = true;
});
