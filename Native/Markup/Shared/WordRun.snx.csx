// A sentence with a link in it is a wrapping row of words: a label has no inline flow, so the
// words of each run are labels of their own, laid out by the row they stand in.
var words = Computed(() =>
{
    var list = new List<string>();
    var at = 0;
    var content = text;
    while (at < content.Length)
    {
        var space = content.IndexOf(' ', at);
        var end = space < 0 ? content.Length : space + 1;
        list.Add(content[at..end]);
        at = end;
    }

    return list;
});
