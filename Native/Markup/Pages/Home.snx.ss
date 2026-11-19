import "Markup/Pages/Pages.snx.ss";

// routes/(app)/+page.svelte.

// gap-10 at every width: the media rule restates it, or page's own media gap would win.
class home {
    gap = 40px;
    media[min-width = 640px] = { gap = 40px; };
}

class hero-panel {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    overflow = "hidden";
    // radial-gradient(120% 140% at 8% 20%, primary 26%, transparent 62%): the box shader's glow,
    // whose shape (a Vector4) the markup sets.
    glow-color = #8171fc42;
}

class roll {
    direction = "vertical";
    align-items = "stretch";
    gap = 20px;
    padding = 16px;
    media[min-width = 640px] = { direction = "horizontal"; align-items = "center"; gap = 24px; padding = 24px; };
    media[min-width = 1024px] = { gap = 32px; padding = 32px; };
}

class roll-cover {
    width = 128px;
    height = 128px;
    shrink = 0;
    border-radius = 6px;
    texture-fit = "cover";
    media[min-width = 640px] = { width = 176px; height = 176px; };
    media[min-width = 1024px] = { width = 240px; height = 240px; };
}

class roll-body {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class roll-title {
    margin-top = 8px;
    font = "Unbounded-300";
    font-size = 20px;
    line-height = 1.25;
    letter-spacing = -0.025;
    font-color = $chalk;
    wrap = true;
    media[min-width = 640px] = { font-size = 24px; };
    media[min-width = 1024px] = { font-size = 30px; };
}

class roll-artist {
    margin-top = 4px;
}

class roll-facts {
    margin-top = 8px;
    wrap = true;
    align-items = "center";
    gap = 8px;
}

class variant-chip {
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    padding-top = 2px;
    padding-bottom = 2px;
    border-radius = 4px;
    border-width = 1px;
    border-color = $gold_45;
}

class weak {
    border-color = $haze;
}

class roll-buttons {
    margin-top = 16px;
    wrap = true;
    gap = 8px;
}

class roll-button {
    grow = 1;
    min-height = 44px;
    padding-left = 12px;
    padding-right = 12px;
    media[min-width = 640px] = { grow = 0; min-height = 44px; };
}

class primary-icon {
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $white;
}

class prompt {
    margin-top = 16px;
    max-width = 448px;
    direction = "vertical";
    align-items = "stretch";
    padding = 12px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $gold_45;
}

class prompt-line {
    margin-top = 6px;
}

class rendition {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $ember;
}

// ── The odds ───────────────────────────────────────────────────────────────────────────────

class odds {
    margin-top = 20px;
    max-width = 320px;
    direction = "vertical";
    align-items = "stretch";
    media[min-width = 640px] = { max-width = 384px; };
}

class odds-legend {
    margin-bottom = 8px;
    align-items = "center";
    justify = "between";
    gap = 12px;
}

class odds-side {
    align-items = "center";
    gap = 6px;
}

class odds-text {
    font = "JetBrainsMono-400";
    font-size = 9.92px;
    letter-spacing = 0.13;
    text-transform = "uppercase";
    font-color = $fog;
}

class dot {
    width = 6px;
    height = 6px;
    border-radius = 9999px;
}

class dot-gold { fill = $gold; }
class dot-ember { fill = $ember; }
class dot-deezer { fill = $deezer; }
class unlit { opacity = 0; }

class odds-track {
    height = 28px;
    align-items = "center";
}

class odds-fill {
    position = "absolute";
    top = 10px;
    height = 8px;
    border-radius = 6px;
}

class odds-library { left = 0px; fill = $gold; }
class fill-ember { fill = $ember; }
class fill-deezer { fill = $deezer; }

class odds-seam {
    position = "absolute";
    top = 6px;
    width = 3px;
    height = 16px;
    translate-x = -1.5;
    border-radius = 9999px;
    fill = $chalk;
}

class odds-input {
    position = "absolute";
    left = 0px;
    right = 0px;
    top = 0px;
    bottom = 0px;
    background = #00000000;
    foreground = #00000000;
}

class mix {
    margin-top = 12px;
    align-items = "center";
    gap = 8px;
}

class mix-label {
    margin-right = 4px;
    shrink = 0;
}

class pill {
    grow = 1;
    direction = "horizontal";
    align-items = "center";
    justify = "center";
    gap = 8px;
    min-height = 44px;
    padding-left = 12px;
    padding-right = 12px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { border-color = $surface_300; };
    media[min-width = 640px] = { grow = 0; min-height = 32px; };
}

class pill-ember { border-color = $ember_45; }
class pill-deezer { border-color = $deezer_45; }

class pill-dot {
    width = 8px;
    height = 8px;
    border-radius = 9999px;
    border-width = 1px;
}

class dot-off { border-color = $fog; }

class pill-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class on { font-color = $chalk; }

// ── Skeleton hero ──────────────────────────────────────────────────────────────────────────

class sk-eyebrow { width = 80px; height = 12px; }
class sk-title { margin-top = 12px; width = 75%; max-width = 448px; height = 28px; }
class sk-artist { margin-top = 8px; width = 160px; height = 16px; }
class sk-facts { margin-top = 12px; width = 128px; height = 12px; }
class sk-button { width = 96px; height = 44px; border-radius = 6px; }
class sk-button-wide { width = 128px; height = 44px; border-radius = 6px; }

class resting {
    margin = 24px;
    font = "Golos-400";
    font-size = 16px;
    font-color = $fog;
}

// ── Paste box ──────────────────────────────────────────────────────────────────────────────

class paste {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    padding = 16px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0_50;
    media[min-width = 640px] = { padding = 20px; };
}

class paste-head {
    margin-bottom = 12px;
    align-items = "center";
    gap = 8px;
}

class paste-icon {
    font = "Heroicons";
    font-size = 14px;
    line-height = 0;
    font-color = $gold;
}

class tone-count {
    font-color = $primary_400;
}

class paste-row {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    media[min-width = 640px] = { direction = "horizontal"; };
}

class paste-field {
    grow = 1;
    min-width = 0px;
    height = 44px;
}

class tape-box {
    margin-top = 12px;
    padding-left = 16px;
    direction = "vertical";
    align-items = "stretch";
}

class tape-rule {
    position = "absolute";
    left = 0px;
    top = 0px;
    bottom = 0px;
    width = 1px;
    fill = $haze;
    overflow = "hidden";
}

class tape {
    max-height = 224px;
    padding-right = 4px;
    direction = "vertical";
    align-items = "stretch";
    overflow-y = "scroll";
}

class tape-row {
    min-width = 0px;
    align-items = "center";
    gap = 10px;
    padding-top = 4px;
    padding-bottom = 4px;
}

class tape-number {
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $surface_400;
}

class tape-words {
    grow = 1;
    min-width = 0px;
    align-items = "center";
}

class tape-name {
    min-width = 0px;
    shrink = 1;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class tape-artist {
    min-width = 0px;
    shrink = 1;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
    truncate = true;
}

class paste-note {
    margin-top = 8px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
    wrap = true;
}

// ── Shelves ────────────────────────────────────────────────────────────────────────────────

class shelf {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
}

class shelf-label {
    margin-bottom = 12px;
}

class shelf-head {
    margin-bottom = 12px;
    align-items = "center";
    gap = 12px;
}

class shelf-link {
    direction = "horizontal";
    align-items = "center";
    gap = 6px;
    min-height = 36px;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { border-color = $gold; };
    state[disabled] = { opacity = 0.6; };
}

class shelf-link-icon {
    font = "Heroicons";
    font-size = 14px;
    line-height = 0;
    font-color = $chalk;
}

class shelf-link-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class shelf-row {
    gap = 16px;
    padding-bottom = 8px;
    overflow-x = "scroll";
    scroll-x-requires-shift = true;
}

class artist-cloud {
    wrap = true;
    gap = 8px;
}

class sk-chip {
    height = 36px;
    border-radius = 9999px;
}

class artist-chip {
    group = true;
    direction = "horizontal";
    align-items = "center";
    gap = 6px;
    min-height = 36px;
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    state[hovered] = { border-color = $gold; };
}

class artist-chip-name {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    state[group-hovered] = { font-color = $gold; };
}

class artist-chip-count {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
}

class artist-more {
    min-height = 36px;
    padding-left = 12px;
    padding-right = 12px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $surface_400;
    state[hovered] = { border-color = $gold; };
}

class artist-more-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class picks {
    gap = 16px;
    padding = 8px;
    overflow-x = "scroll";
    scroll-x-requires-shift = true;
    media[min-width = 640px] = { gap = 24px; };
}

class pick-column {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    gap = 16px;
    media[min-width = 640px] = { gap = 24px; };
}
