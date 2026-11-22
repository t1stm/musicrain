import "Assets/Styles/common.snx.ss";
import "Markup/Shared/Shared.snx.ss";

// components/player: every shape and the pieces they share.

// The whole window, over the page: only what's on it takes the pointer.
class player-layer {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    pointer-events = "children";
    z-index = 200;
}

// ── The bar ─────────────────────────────────────────────────────────────────────────────────

// w-[min(100%-2rem,80rem)], centred.
class bar {
    position = "absolute";
    left = 16px;
    right = 16px;
    bottom = 16px;
    margin-left = "auto";
    margin-right = "auto";
    max-width = 1280px;
    align-items = "center";
    justify = "between";
    min-height = 53px;
    gap = 0px;
    padding-left = 16px;
    padding-right = 16px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100_85;
    background-blur = { method = dual_kawase; strength = 5; };
}

class phone-bar {
    position = "absolute";
    left = 8px;
    right = 8px;
    bottom = 8px;
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 12px;
    padding-bottom = 6px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100_85;
    background-blur = { method = dual_kawase; strength = 5; };
}

class phone-row {
    align-items = "center";
    gap = 12px;
}

class phone-controls {
    align-items = "center";
    justify = "between";
}

class docks {
    shrink = 0;
    align-items = "center";
    gap = 8px;
}

// ── Controls ────────────────────────────────────────────────────────────────────────────────

class controls {
    shrink = 0;
    align-items = "center";
    gap = 4px;
    media[min-width = 640px] = { gap = 8px; };
}

class control {
    padding = 0px;
    border-radius = 8px;
}

class filled {
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
}

class control-icon {
    font = "Heroicons";
    font-color = $white;
}

// ── Track info ──────────────────────────────────────────────────────────────────────────────

class track-info {
    grow = 1;
    min-width = 0px;
    align-items = "center";
    justify = "end";
    gap = 8px;
    media[min-width = 640px] = { grow = 0; max-width = 224px; };
}

class sleeve {
    width = 40px;
    height = 40px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
    cursor = "pointer";
}

class sleeve-phone {
    width = 48px;
    height = 48px;
}

class idle {
    opacity = 0.4;
    cursor = "default";
}

class track-words {
    grow = 1;
    min-width = 0px;
    padding = 0px;
    direction = "vertical";
    align-items = "end";
    justify = "center";
}

class track-name {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
    truncate = true;
    min-width = 0px;
    shrink = 1;
}

class track-idle {
    font-color = $fog;
}

class track-hint {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $surface_400;
    truncate = true;
}

// The phone's version: sleeve first, words left-aligned and larger.
class phone {
    justify = "start";
    align-items = "start";
    font-size = 15px;
    line-height = 1.35;
}

class hint-phone {
    font-size = 13px;
}

// ── Seek bar and gauge ─────────────────────────────────────────────────────────────────────

class seek {
    grow = 1;
    min-width = 0px;
    align-items = "center";
    gap = 8px;
    media[min-width = 640px] = { max-width = 512px; };
}

class micro {
    z-index = 2;
    direction = "vertical";
    align-items = "stretch";
    justify = "end";
    gap = 0px;
    max-width = 100000px;
}

class seek-wide {
    media[min-width = 640px] = { max-width = 100000px; };
}

class seek-phone {
    gap = 0px;
}

// gauge 14 + clock 34 = the 48px column, so the line lands on the title's edge
class time-lead {
    min-width = 34px;
    margin-right = 12px;
    text-align = "right";
}

class time-tail {
    min-width = 48px;
    margin-left = 12px;
}

class seek-times {
    justify = "between";
}

class time {
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    shrink = 0;
}

class seek-track {
    grow = 1;
    min-width = 0px;
    height = 8px;
    border-radius = 8px;
    background = $surface_200;
    secondary = $primary_0;
    foreground = $primary_500;
    thumb = $white;
    thumb-size = 12;
    hit-slop = 6;
}

class micro-track {
    grow = 0;
    height = 4px;
    margin-top = 4px;
    border-radius = 0px;
}

class buffering {
    foreground = $surface_400;
}

class gauge {
    height = 28px;
    width = 14px;
    shrink = 0;
    border-radius = 4px;
    border-width = 1px;
    border-color = $primary_0;
    fill = $dark_0;
    overflow = "hidden";
}

class edge {
    z-index = 2;
    position = "absolute";
    left = 0px;
    top = 0px;
    bottom = 0px;
    width = 2px;
    height = "auto";
    border-radius = 0px;
    border-width = 0px;
}

class gauge-level {
    position = "absolute";
    left = 0px;
    right = 0px;
    bottom = 0px;
    border-top = 1px;
    border-color = $primary_500;
    fill = $primary_0_40;
}

// ── Docks, shape, quality, volume ───────────────────────────────────────────────────────────

class dock {
    shrink = 0;
}

// Pressed or current: the surface only. The web's class:text-chalk loses to the text-fog beside
// it (Tailwind emits text-fog later), so the label stays fog there; this matches what it shows.
class on {
    fill = $surface_200;
}

class dock-badge {
    position = "absolute";
    right = 2px;
    top = 2px;
    min-width = 16px;
    height = 16px;
    padding-left = 4px;
    padding-right = 4px;
    align-items = "center";
    justify = "center";
    border-radius = 9999px;
    fill = $primary_600;
}

class dock-count {
    font = "JetBrainsMono-500";
    font-size = 9px;
    line-height = 1.7778;
    font-color = $white;
}

class shape {
    shrink = 0;
    state[disabled] = { opacity = 0.4; };
}

class chip {
    shrink = 0;
    direction = "horizontal";
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 4px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { border-color = $primary_0; };
}

class chip-text {
    font = "JetBrainsMono-400";
    font-size = 10px;
    letter-spacing = 0.08;
    text-transform = "uppercase";
    font-color = $fog;
}

class chip-stacked {
    direction = "vertical";
    padding-left = 7px;
    padding-right = 7px;
    padding-top = 5px;
    padding-bottom = 5px;
}

class chip-line {
    line-height = 1.3;
}

class chip-chalk {
    font-color = $chalk;
}

class pop-layer {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
}

class pop-shade {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    padding = 0px;
    cursor = "default";
}

class quality-pop {
    position = "absolute";
    width = 208px;
    direction = "vertical";
    align-items = "stretch";
    padding = 8px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
}

class pop-eyebrow {
    margin-bottom = 4px;
    margin-left = 4px;
}

class bitrate-eyebrow {
    margin-top = 12px;
}

class quality-grid {
    wrap = true;
    gap = 4px;
}

class quality-cell {
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 4px;
    state[hovered] = { fill = $surface_200; };
}

class picked {
    fill = $primary_600;
    state[hovered] = { fill = $primary_600; };
}

class codec-cell {
    width = 61px;
}

class bitrate-cell {
    width = 35px;
}

class quality-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class quality-mono {
    font = "JetBrainsMono-400";
    font-size = 10px;
}

class volume {
    visible = false;
    width = 96px;
    shrink = 0;
    align-items = "center";
    gap = 8px;
    media[min-width = 640px] = { visible = true; };
}

class volume-icon {
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $white;
}

class volume-track {
    grow = 1;
    height = 4px;
    border-radius = 4px;
    background = $surface_200;
    foreground = $primary_0;
}

// ── Micro ──────────────────────────────────────────────────────────────────────────────────

class micro-shape {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    direction = "vertical";
    align-items = "stretch";
    justify = "center";
    gap = 8px;
    padding-top = 12px;
    padding-left = 12px;
    padding-right = 12px;
    fill = $dark_0;
    overflow = "hidden";
}

class micro-cover {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    texture-fit = "cover";
    blur = 2;
}

class cover-shade {
    // Over the cover however late its texture arrives: a loaded image re-queues behind nothing.
    z-index = 1;
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    fill = $dark_0_74;
}

class micro-rail {
    z-index = 2;
    position = "absolute";
    left = 0px;
    right = 0px;
    top = 0px;
    height = 1px;
    fill = $haze;
}

class holding {
    fill = $gold;
}

class synced {
    fill = $primary_0;
}

class micro-words {
    z-index = 2;
    grow = 1;
    direction = "vertical";
    align-items = "center";
    justify = "center";
    gap = 2px;
}

class micro-name {
    font = "Golos-500";
    font-size = 15.2px;
    font-color = $chalk;
    text-align = "center";
    line-clamp = 2;
    wrap = true;
}

class micro-artist {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class micro-controls {
    z-index = 2;
    justify = "center";
}

// ── The full shape ─────────────────────────────────────────────────────────────────────────

class full {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    direction = "vertical";
    align-items = "stretch";
    justify = "center";
    gap = 20px;
    padding = 24px;
    fill = $dark_0;
    overflow = "hidden";
}

class full-cover {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    texture-fit = "cover";
    blur = 24;
}

class full-body {
    z-index = 2;
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    justify = "center";
    gap = 20px;
}

class docked {
    padding-right = 404px;
}

class record-sleeve {
    shrink = 0;
    border-radius = 8px;
    texture-fit = "cover";
}

class record {
    align-items = "end";
    justify = "center";
    gap = 48px;
}

// The grid's minmax(0, 26rem) column: 416px when there is room, less when there isn't.
class record-words {
    direction = "vertical";
    padding-bottom = 6px;
    min-width = 0px;
    basis = 416px;
    shrink = 1;
}

class record-phone {
    direction = "vertical";
    align-items = "center";
    gap = 20px;
}

class record-phone-lyrics {
    direction = "vertical";
    align-items = "center";
    gap = 9px;
}

class pane-phone {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class record-lyrics {
    grow = 1;
    min-height = 0px;
    align-items = "stretch";
    justify = "center";
    gap = 40px;
}

class record-column {
    shrink = 0;
    direction = "vertical";
    align-items = "center";
    justify = "center";
    gap = 9px;
}

class pane-column {
    grow = 1;
    min-height = 0px;
    max-width = 416px;
    direction = "vertical";
    align-items = "stretch";
}

class words {
    direction = "vertical";
    align-items = "start";
    gap = 2px;
    min-width = 0px;
}

class centered {
    align-items = "center";
    text-align = "center";
}

class album-link {
    padding = 0px;
    margin-bottom = 6px;
    min-width = 0px;
}

class album-text {
    truncate = true;
}

// clamp(1.35rem, 5vw, 2rem), 1.15, -0.02em.
class full-title {
    font = "Unbounded-300";
    font-size = 32px;
    letter-spacing = -0.02;
    line-height = 1.15;
    font-color = $chalk;
    wrap = true;
}

class full-seek {
    justify = "center";
}

class full-seek-inner {
    grow = 1;
    max-width = 896px;
}

class full-controls {
    justify = "center";
}

class rail {
    z-index = 2;
    position = "absolute";
    right = 12px;
    bottom = 12px;
    align-items = "center";
    gap = 12px;
}

// ── Lyrics ─────────────────────────────────────────────────────────────────────────────────

class lyrics {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class lyrics-note {
    font = "JetBrainsMono-400";
    font-size = 12.48px;
    font-color = $fog;
    margin-top = 14px;
    margin-left = 4px;
}

class lyrics-failed {
    font-color = $ember;
}

class lyrics-plain {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    overflow-y = "scroll";
    scrollbar = false;
}

class lyrics-text {
    font = "Golos-400";
    font-size = 18px;
    line-height = 1.5556;
    font-color = $chalk;
    opacity = 0.8;
    wrap = true;
}

class lyrics-list {
    grow = 1;
    min-height = 0px;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
    overflow-y = "scroll";
    scrollbar = false;
}

class lyrics-pad {
    shrink = 0;
}

class lyrics-blank {
    shrink = 0;
    height = 32px;
}

class lyric {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    padding-left = 4px;
    padding-right = 4px;
    padding-top = 5px;
    padding-bottom = 5px;
    border-radius = 4px;
    opacity = 0.62;
    state[hovered] = { opacity = 0.88; };
}

class past {
    opacity = 0.42;
}

class active {
    opacity = 1;
    font-color = $chalk;
}

class lyric-text {
    font = "Golos-500";
    font-size = 18px;
    line-height = 1.375;
    font-color = $fog;
    wrap = true;
    media[min-width = 640px] = { font-size = 20px; };
}
