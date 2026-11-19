// The LRC box: one field, with the line at the playhead banded in gold and Lirika's flagged
// lines marked in ember, behind the text. Placed each frame only if something moved.
var studio = model;
TextInput editor = null!;
var band = State<(float Top, float Height)?>(null);
var marks = State(new List<float>());
var key = "";

float Top(int index)
{
    var text = studio.Lrc.Peek;
    var offset = 0;
    for (var line = 0; line < index; line++)
    {
        var newline = text.IndexOf('\n', offset);
        if (newline == -1) return editor.CaretPoint(text.Length).Y;
        offset = newline + 1;
    }

    return editor.CaretPoint(offset).Y;
}

OnMount(() =>
{
    studio.Attach(editor);
    Frame.Tick(() =>
    {
        var line = studio.NowLine.Peek;
        var flags = studio.FlaggedLines.Peek;
        // The last caret's height too: a new LRC arrives before the editor lays it out, and
        // its lines all read as the first until then.
        var laidOut = editor.CaretPoint(studio.Lrc.Peek.Length).Y;
        var next = $"{line}|{editor.ScrollY:0.0}|{editor.Computed.Width:0}|{laidOut:0.0}|{studio.Lrc.Peek.GetHashCode()}|{string.Join(',', flags)}";
        if (next == key) return true;
        key = next;

        var origin = editor.TextOrigin.Y - editor.ScrollY;
        var height = editor.TextLineHeight;
        if (line >= 0)
        {
            var top = Top(line);
            var bottom = line + 1 < studio.LineStamps.Peek.Count ? Top(line + 1) : top + height;
            band.Value = (origin + top, Math.Max(height, bottom - top));
        }
        else
        {
            band.Value = null;
        }

        marks.Value = flags.Select(flag => origin + Top(flag) + height / 2 - 3).ToList();
        return true;
    });
});
