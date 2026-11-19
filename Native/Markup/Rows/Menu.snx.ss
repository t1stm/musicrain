import "Assets/Styles/common.snx.ss";
import "Markup/Shared/Shared.snx.ss";

// TrackMenu: the lifted row over a shade, and its moves.

class menu-layer {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
}

class menu-shade {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    padding = 0px;
    fill = $dark_0_75;
    cursor = "default";
}

class menu-wrap {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    align-items = "center";
    justify = "center";
    padding = 8px;
    pointer-events = "children";
}

class menu-column {
    direction = "vertical";
    align-items = "stretch";
    max-width = 100%;
    gap = 10px;
    shrink = 0;
}

class menu-lifted {
    align-self = "center";
    align-items = "center";
    gap = 12px;
    padding = 10px;
    min-width = 0px;
    max-width = 512px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
}

// p-1.5 around the copied row, which fills the card.
class lifted-copy {
    padding = 6px;
    direction = "vertical";
    align-items = "stretch";
}

class menu-cover {
    width = 44px;
    height = 44px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class menu-words {
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class menu-name {
    font = "Golos-500";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class menu-credit {
    font = "Golos-400";
    font-size = 12.64px;
    font-color = $fog;
    truncate = true;
}

class menu-folder-tile {
    width = 44px;
    height = 44px;
    shrink = 0;
    align-items = "center";
    justify = "center";
    border-radius = 4px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
}

class menu-folder-icon {
    font = "Heroicons";
    font-size = 20px;
    line-height = 0;
    font-color = $fog;
}

class menu-body {
    direction = "vertical";
    align-items = "stretch";
    min-width = 256px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    overflow = "hidden";
}

class menu-row {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    min-height = 52px;
    gap = 14px;
    padding-left = 16px;
    padding-right = 16px;
    state[hovered] = { fill = $surface_200; };
    state[disabled] = { opacity = 0.6; };
}

class ruled {
    border-top = 1px;
    border-color = $haze;
}

class menu-icon {
    shrink = 0;
    font = "Heroicons";
    font-size = 18px;
    line-height = 0;
    font-color = $fog;
}

class accent {
    font-color = $primary_500;
}

class menu-text {
    grow = 1;
    min-width = 0px;
    font = "Golos-400";
    font-size = 16px;
    font-color = $chalk;
    truncate = true;
}

class menu-trailing {
    shrink = 0;
    font = "Heroicons";
    font-size = 18px;
    line-height = 0;
    font-color = $fog;
}

class menu-note {
    margin = 12px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
    wrap = true;
}

class menu-failed {
    margin-left = 16px;
    margin-right = 16px;
    margin-top = 12px;
    margin-bottom = 12px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $ember;
    wrap = true;
}

// ── Pickers ────────────────────────────────────────────────────────────────────────────────

class picker-list {
    direction = "vertical";
    align-items = "stretch";
    max-height = 320px;
    min-width = 0px;
    overflow-y = "scroll";
}

class picker-naming {
    align-items = "center";
    gap = 8px;
    min-height = 52px;
    padding-left = 16px;
    padding-right = 16px;
}

class picker-field {
    grow = 1;
    min-width = 0px;
}

class create-button {
    shrink = 0;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 4px;
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
    state[disabled] = { opacity = 0.6; };
}

class create-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $white;
}

class picker-new-tile {
    width = 32px;
    height = 32px;
    shrink = 0;
    align-items = "center";
    justify = "center";
    border-radius = 4px;
    border-width = 1px;
    border-color = $surface_400;
}

class picker-new-icon {
    font = "Heroicons";
    font-size = 14px;
    line-height = 0;
    font-color = $fog;
}

class picker-cover {
    width = 32px;
    height = 32px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class picker-name-line {
    grow = 1;
    min-width = 0px;
    align-items = "center";
}

class picker-owner {
    shrink = 0;
    font = "Golos-400";
    font-size = 16px;
    font-color = $fog;
}

class picker-count {
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
}

class picker-added {
    shrink = 0;
    align-items = "center";
    gap = 6px;
}

class picker-check {
    width = 20px;
    height = 20px;
    align-items = "center";
    justify = "center";
    border-radius = 9999px;
    fill = $primary_600;
}

class picker-check-icon {
    font = "Heroicons";
    font-size = 12px;
    line-height = 0;
    font-color = $white;
}

class picker-added-text {
    font = "Golos-400";
    font-size = 16px;
    font-color = $primary_500;
}

class replace-search {
    gap = 8px;
    padding = 8px;
}

class replace-search-icon {
    font-size = 14px;
    line-height = 0;
    font-color = $chalk;
}

class replace-list {
    direction = "vertical";
    align-items = "stretch";
    height = 320px;
    min-width = 0px;
    overflow-y = "scroll";
}

class replace-cover {
    width = 36px;
    height = 36px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class replace-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class replace-name {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class replace-artist {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class replace-time {
    min-width = 40px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class replace-skeleton {
    align-items = "center";
    gap = 12px;
    min-height = 52px;
    padding-left = 16px;
    padding-right = 16px;
}

class sk-replace-cover { width = 36px; height = 36px; }
class sk-line-short { width = 40%; height = 12px; }

class badge {
    direction = "horizontal";
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    border-radius = 9999px;
}
