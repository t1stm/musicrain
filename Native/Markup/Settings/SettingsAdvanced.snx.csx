App.SetTitle("Advanced · Settings · musicrain");
var vibrations = Advanced.Vibrations.Select(vibration => (vibration.Milliseconds.ToString(), vibration.Label)).ToList();
var vibration = State(Advanced.VibrationMs.Peek.ToString());
Effect(() => vibration.Value = Advanced.VibrationMs.Value.ToString());
