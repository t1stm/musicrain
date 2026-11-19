var serviceName = name;
var member = user;
var username = member.Text("username") ?? "";
var staff = member.Text("role") != null;
var title = staff ? note : null;
var who = new[] { AdminModel.Pair("username", username) };
