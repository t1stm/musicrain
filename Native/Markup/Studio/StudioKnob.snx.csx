// One of the aligner's settings: a choice, or a number on a slider.
var studio = model;
var setting = knob;
var choices = StudioModel.KnobChoices(setting);
var off = Computed(() => studio.KnobOff(setting));
var number = State(studio.KnobNumber(setting));
Effect(() => number.Value = studio.KnobNumber(setting));
