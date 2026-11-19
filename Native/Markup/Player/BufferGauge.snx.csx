// The buffer gauge, or on the full shape the rain on the screen's left edge.
var player = Context.Player;
var level = Computed(() => LiteralOrComputable.Percent((float)Math.Min(player.Ahead.Value / Audio.Player.RunwaySeconds, 1) * 100));
