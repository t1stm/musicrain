var serviceName = name;
var item = track;
var id = item.Text("id") ?? "";
var what = item.Text("name") ?? id;
var format = item.Text("format");
var which = new[] { AdminModel.Pair("id", id) };
