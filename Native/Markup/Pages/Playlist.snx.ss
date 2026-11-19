import "Markup/Pages/Pages.snx.ss";
import "Markup/Rows/Rows.snx.ss";

// routes/(app)/playlist/+page.svelte.

class owner-line {
    align-items = "center";
}

class facts {
    wrap = true;
}

class rename {
    max-width = 448px;
    gap = 8px;
}

class rename-field {
    grow = 1;
}

class confirm {
    align-items = "center";
    gap = 8px;
}

class share {
    direction = "vertical";
    align-items = "stretch";
    gap = 10px;
    margin-left = 12px;
    margin-right = 12px;
    padding = 16px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    media[min-width = 640px] = { margin-left = 32px; margin-right = 32px; max-width = 448px; };
}

class share-gap {
    margin-top = 10px;
    direction = "vertical";
    align-items = "stretch";
}

class editor-row {
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 12px;
    min-height = 48px;
    padding = 0px;
    border-bottom = 1px;
    border-color = $haze;
}

class initial {
    width = 32px;
    height = 32px;
    shrink = 0;
    align-items = "center";
    justify = "center";
    border-radius = 9999px;
    fill = $surface_200;
}

class initial-text {
    font = "Golos-600";
    font-size = 13px;
    font-color = $primary_500;
}

class editor-name {
    grow = 1;
    min-width = 0px;
    font = "Golos-400";
    font-size = 16px;
    font-color = $chalk;
    truncate = true;
}

// On labels, which have no padding: margins.
class inset {
    margin-left = 16px;
    margin-right = 16px;
    media[min-width = 640px] = { margin-left = 32px; margin-right = 32px; };
}

class empty-list {
    margin = 8px;
}

class tracks {
    align-items = "stretch";
}

class track-row {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 12px;
    padding = 8px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
    state[pressed] = { fill = $surface_200; };
}

class track-number {
    width = 24px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class track-cover {
    width = 40px;
    height = 40px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class track-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class track-name {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class track-credit {
    min-width = 0px;
    align-items = "center";
}

class added-by {
    shrink = 0;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class track-time {
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
}

class track-dots {
    visible = false;
    opacity = 0;
    state[group-hovered] = { opacity = 1; };
    media[min-width = 640px] = { visible = true; };
}

class track-remove {
    width = 36px;
    height = 36px;
    shrink = 0;
    padding = 0px;
    border-radius = 4px;
    opacity = 0;
    state[group-hovered] = { opacity = 1; };
    state[hovered] = { opacity = 1; fill = $surface_200; };
}

class track-remove-text {
    font = "Golos-400";
    font-size = 16px;
    font-color = $fog;
}

class more {
    margin-left = 8px;
    margin-right = 8px;
    margin-top = 8px;
    min-height = 44px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}
