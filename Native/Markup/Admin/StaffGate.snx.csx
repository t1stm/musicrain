// Who may see a staff page: signed in, checked, staff, and holding the permission it needs.
var state = Computed(() =>
{
    if (!Account.SignedIn) return "out";
    if (!Account.Checked.Value) return "checking";
    if (!Account.IsStaff) return "outsider";
    return needs != null && !Account.Can(needs) ? "refused" : "passed";
});
Effect(() =>
{
    if (state.Value != "passed") App.SetTitle("musicrain");
});
