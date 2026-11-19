var player = Context.Player;
Button chip = null!;

void Toggle()
{
    var box = chip.Computed;
    player.QualityAnchor = (box.AbsoluteX, box.AbsoluteY, box.Width);
    player.QualityOpen.Value = !player.QualityOpen.Peek;
}
