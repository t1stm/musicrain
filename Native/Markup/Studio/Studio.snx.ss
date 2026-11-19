import "Markup/Admin/Admin.snx.ss";

// components/studio/Studio.svelte.

class studio-frame {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

// page-column: the studio is a centred column of at most max-w-5xl.
class studio-column {
    width = 100%;
    max-width = 1024px;
    direction = "vertical";
    align-items = "stretch";
    gap = 24px;
}

class studio {
    align-items = "center";
    gap = 24px;
    padding-left = 16px;
    padding-right = 16px;
    padding-top = 24px;
    padding-bottom = 16px;
    media[min-width = 640px] = { padding-left = 32px; padding-right = 32px; padding-bottom = 16px; };
}

class studio-head {
    align-items = "end";
    justify = "between";
    gap = 16px;
}

class studio-title {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class playhead {
    shrink = 0;
    direction = "vertical";
    align-items = "end";
}

class playhead-time {
    font = "JetBrainsMono-400";
    font-size = 18px;
    line-height = 1.5556;
    font-color = $gold;
}

class status {
    margin-top = -12px;
    min-height = 24px;
    direction = "vertical";
    align-items = "stretch";
}

class steps {
    margin-bottom = 6px;
    padding-left = 16px;
    direction = "vertical";
    align-items = "stretch";
    gap = 2px;
}

class step-row {
    justify = "between";
    gap = 12px;
}

class busy {
    align-items = "center";
    gap = 12px;
}

class busy-rain {
    width = 4px;
    height = 20px;
    shrink = 0;
    border-radius = 9999px;
    fill = $haze;
    overflow = "hidden";
}

class busy-text {
    grow = 1;
    min-width = 0px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    wrap = true;
}

class small-fog {
    min-width = 0px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.625;
    font-color = $fog;
    wrap = true;
}

class small-ember {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $ember;
    wrap = true;
}

class mono-small {
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class mono-text {
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class chalk { font-color = $chalk; }
class grows { grow = 1; min-width = 0px; }
class start { align-self = "start"; }

class search-row {
    gap = 8px;
}

class studio-field {
    min-height = 40px;
}

class studio-button {
    shrink = 0;
    padding-left = 14px;
    padding-right = 14px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    state[hovered] = { border-color = $surface_300; fill = $surface_200; };
    state[disabled] = { opacity = 0.5; };
}

class studio-button-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class results {
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-bottom = 1px;
    border-color = $haze;
}

class result {
    direction = "horizontal";
    justify = "start";
    wrap = true;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
}

class ears {
    wrap = true;
    align-items = "center";
    column-gap = 12px;
    row-gap = 8px;
}

class ear-strip {
    padding = 4px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $dark_0;
}

class ear {
    min-height = 40px;
    padding-left = 12px;
    padding-right = 12px;
    border-radius = 6px;
    overflow = "hidden";
    state[disabled] = { opacity = 0.4; };
}

class ear-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class picked {
    fill = $surface_300;
    font-color = $chalk;
}

class stem {
    fill = $primary_0_18;
    border-width = 1px;
    border-color = $primary_0;
    font-color = $primary_400;
}

class role {
    media[min-width = 640px] = { grow = 1; };
}

class aligner {
    padding-left = 14px;
    padding-right = 14px;
    padding-top = 10px;
    padding-bottom = 10px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
}

class aligner-summary {
    align-items = "center";
    gap = 8px;
    cursor = "pointer";
}

class aligner-body {
    direction = "vertical";
    align-items = "stretch";
}

class knobs {
    margin-top = 12px;
    gap = 14px;
    min-column = 224;
}

class knob {
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
    gap = 4px;
}

class knob-head {
    align-items = "center";
    justify = "between";
    gap = 8px;
}

class knob-slider {
    height = 4px;
    margin-top = 14px;
    margin-bottom = 14px;
    border-radius = 9999px;
    background = $haze;
    foreground = $primary_0;
    hit-slop = 12;
}

class pane-switch {
    padding = 4px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $dark_0;
}

class segment {
    grow = 1;
    min-height = 40px;
    border-radius = 6px;
    padding = 0px;
}

class segment-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class sheets {
    direction = "vertical";
    align-items = "stretch";
    gap = 24px;
    media[min-width = 1024px] = { direction = "horizontal"; align-items = "start"; };
}

class sheet {
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
    gap = 10px;
    padding = 14px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
}

class sheet-source {
    media[min-width = 1024px] = { grow = 5; basis = 0px; };
}

class sheet-lrc {
    media[min-width = 1024px] = { grow = 7; basis = 0px; };
}

class sheet-head {
    align-items = "center";
    gap = 8px;
}

class wide-only {
    visible = false;
    media[min-width = 1024px] = { visible = true; };
}

class keys {
    margin-left = "auto";
}

class candidate {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
    media[min-width = 1024px] = { margin-left = "auto"; grow = 0; width = 70%; };
}

class studio-area {
    height = 480px;
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
}

class lrc-box {
    height = 480px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    fill = $dark_0;
    overflow = "hidden";
}

class lrc-field {
    position = "absolute";
    // The marks' gutter: a text input has one padding for all sides, so the transparent field
    // starts 10px in, and its text 18px in, as the site's padding-left does.
    left = 10px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    // A text input starts 32px tall, and a set height beats the insets, as in CSS: the box's
    // whole height, or a generated LRC shows its first line only.
    height = 100%;
    padding = 8px;
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
    fill = #00000000;
    border-width = 0px;
}

class band {
    position = "absolute";
    left = 0px;
    right = 0px;
    fill = $gold_17;
    pointer-events = "none";
}

class band-edge {
    position = "absolute";
    left = 0px;
    width = 3px;
    fill = $gold;
    pointer-events = "none";
}

class mark {
    position = "absolute";
    left = 6px;
    width = 6px;
    height = 6px;
    border-radius = 9999px;
    fill = $ember;
    pointer-events = "none";
}

class flagged-head {
    margin-top = 8px;
}

class flagged {
    direction = "vertical";
    align-items = "stretch";
    margin-top = 2px;
    margin-bottom = 2px;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-left = 2px;
    border-color = $ember;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
}

class flagged-line {
    wrap = true;
    gap = 4px;
}

class console {
    shrink = 0;
    wrap = true;
    align-items = "center";
    gap = 8px;
    margin-left = 16px;
    margin-right = 16px;
    margin-bottom = 8px;
    padding = 10px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    media[min-width = 640px] = { margin-left = 32px; margin-right = 32px; margin-bottom = 96px; };
}

class now-line {
    grow = 1;
    min-width = 0px;
}

class now-button {
    grow = 1;
    min-width = 0px;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 10px;
    padding-left = 8px;
    padding-right = 8px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
}

class now-stamp {
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $gold;
}

class now-text {
    min-width = 0px;
    font = "Golos-400";
    font-size = 17px;
    font-color = $chalk;
    truncate = true;
}

class timing {
    gap = 6px;
}

class tooltip-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}
