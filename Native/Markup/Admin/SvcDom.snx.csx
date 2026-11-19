var serviceName = name;
const string staffNote = "Staff accounts are managed on the Staff page: remove them from the staff first";
var cards = Computed(() => new List<AdminModel.Card> { new(snapshot.Items("users").Count.ToString(), "accounts"), new(snapshot.Items("playlists").Count.ToString(), "playlists") });
var users = Computed(() => snapshot.Items("users"));
var playlists = Computed(() => snapshot.Items("playlists"));
