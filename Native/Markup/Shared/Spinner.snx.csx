// An arrow that turns while busy. A label has no rotation, so it pulses instead.
var fade = State(1f);
var running = false;
Effect(() =>
{
    if (!busy)
    {
        fade.Value = 1;
        return;
    }

    if (running) return;
    running = true;
    Frame.Tick(() =>
    {
        if (!Untrack(() => busy))
        {
            running = false;
            fade.Value = 1;
            return false;
        }

        fade.Value = 0.55f + 0.45f * (float)Math.Cos(Frame.Now / 200);
        return true;
    });
});
