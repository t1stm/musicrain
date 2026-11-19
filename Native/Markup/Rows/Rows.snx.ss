import "Assets/Styles/common.snx.ss";
import "Markup/Shared/Shared.snx.ss";

// Rows.cs: song rows, song cards, playlist cards, folder rows and their skeletons.

class square {
    padding-left = 4px;
    padding-right = 4px;
    border-radius = 4px;
}

// text-[0.55rem] font-bold leading-[1.5] tracking-tight: a card's badge is smaller and bolder than a row's.
class square-text {
    font = "JetBrainsMono-700";
    font-size = 8.8px;
    line-height = 1.5;
    letter-spacing = -0.025;
}

class dots {
    group = true;
    width = 28px;
    height = 28px;
    shrink = 0;
    padding = 0px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}

// ── Song row ───────────────────────────────────────────────────────────────────────────────

class song-row {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 12px;
    padding-left = 8px;
    padding-right = 8px;
    padding-top = 8px;
    padding-bottom = 8px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
    state[pressed] = { fill = $surface_200; };
    media[min-width = 640px] = { gap = 14px; padding-left = 10px; padding-right = 10px; };
}

class row-number {
    width = 24px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class row-cover {
    width = 44px;
    height = 44px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class row-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class row-name {
    font = "Golos-500";
    font-size = 14px;
    line-height = 1.375;
    font-color = $chalk;
    wrap = true;
    line-clamp = 2;
}

class row-credit {
    min-width = 0px;
    align-items = "center";
}

class row-meta {
    shrink = 0;
    font = "Golos-400";
    font-size = 12.64px;
    font-color = $fog;
}

class row-phone-meta {
    font = "JetBrainsMono-400";
    media[min-width = 640px] = { visible = false; };
}

class row-facts {
    visible = false;
    shrink = 0;
    align-items = "center";
    gap = 10px;
    media[min-width = 640px] = { visible = true; };
}

class long-chip {
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $gold_45;
}

class long-text {
    font = "JetBrainsMono-400";
    font-size = 9.6px;
    letter-spacing = 0.09;
    text-transform = "uppercase";
    font-color = $gold;
}

class row-duration {
    width = 56px;
    font = "JetBrainsMono-400";
    font-size = 12.64px;
    font-color = $fog;
    text-align = "end";
}

// The copy in the track menu's lift: Lift.svelte clones the row, open menu and all.
class row-lifted {
    pointer-events = "none";
}

class actions-shown {
    media[min-width = 640px] = { opacity = 1; };
}

class row-actions {
    shrink = 0;
    align-items = "center";
    justify = "end";
    gap = 6px;
    state[group-hovered] = { opacity = 1; };
    media[min-width = 640px] = { opacity = 0; };
}

class row-play {
    visible = false;
    direction = "horizontal";
    align-items = "center";
    gap = 4px;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 5px;
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
    media[min-width = 640px] = { visible = true; };
}

class row-play-icon {
    font = "Heroicons";
    font-size = 14px;
    line-height = 0;
    font-color = $white;
}

class row-play-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $white;
}

class row-queue {
    visible = false;
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
    media[min-width = 640px] = { visible = true; };
}

class row-queue-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class room {
    border-width = 0px;
    fill = $primary_600;
    font-color = $white;
}

// ── Skeletons ──────────────────────────────────────────────────────────────────────────────

class skeleton-row {
    align-items = "center";
    gap = 12px;
    padding-left = 8px;
    padding-right = 8px;
    padding-top = 8px;
    padding-bottom = 8px;
    media[min-width = 640px] = { gap = 14px; padding-left = 10px; padding-right = 10px; };
}

class sk-number { width = 24px; height = 12px; }
class sk-cover { width = 44px; height = 44px; shrink = 0; }

class sk-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "start";
    gap = 6px;
    padding-top = 4px;
    padding-bottom = 4px;
}

class sk-line-long { width = 60%; max-width = 288px; height = 12px; }
class sk-line-short { width = 40%; max-width = 192px; height = 12px; }

class sk-duration {
    visible = false;
    width = 56px;
    height = 12px;
    media[min-width = 640px] = { visible = true; };
}

// ── Song card ──────────────────────────────────────────────────────────────────────────────

class song-card {
    group = true;
    width = 144px;
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    media[min-width = 640px] = { width = 192px; };
}

class song-art {
    width = 144px;
    height = 144px;
    shrink = 0;
    padding = 0px;
    border-radius = 4px;
    media[min-width = 640px] = { width = 192px; height = 192px; };
}

class song-art-skeleton {
    width = 144px;
    height = 144px;
    media[min-width = 640px] = { width = 192px; height = 192px; };
}

class song-sleeve {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    border-radius = 4px;
    texture-fit = "cover";
}

class song-veil {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    border-radius = 4px;
    fill = $dark_0_45;
    opacity = 0;
    pointer-events = "none";
    state[group-hovered] = { opacity = 1; };
}

class song-cue {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    width = 44px;
    height = 44px;
    margin = "auto";
    align-items = "center";
    justify = "center";
    border-radius = 9999px;
    fill = $primary_600;
    opacity = 0;
    pointer-events = "none";
    state[group-hovered] = { opacity = 1; };
}

class song-cue-icon {
    font = "Heroicons";
    font-size = 18px;
    line-height = 0;
    font-color = $white;
}

class song-badge {
    position = "absolute";
    left = 6px;
    top = 6px;
    pointer-events = "none";
}

class song-words {
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class song-name {
    font = "Golos-500";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class song-add {
    position = "absolute";
    right = 0px;
    bottom = 0px;
    width = 32px;
    height = 32px;
    padding = 0px;
    border-radius = 9999px;
    fill = $primary_600;
    opacity = 0;
    state[group-hovered] = { opacity = 1; };
}

class added {
    fill = $primary_0;
    opacity = 1;
}

class song-add-icon {
    font = "Heroicons";
    font-size = 20px;
    line-height = 0;
    font-color = $white;
}

// ── Playlist card ──────────────────────────────────────────────────────────────────────────

class playlist-card {
    direction = "vertical";
    align-items = "stretch";
    justify = "start";
    padding = 0px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    overflow = "hidden";
    state[hovered] = { border-color = $surface_300; };
}

class card-rail {
    height = 1px;
    shrink = 0;
    fill = $haze;
}

class public { fill = $primary_0; }
class friends { fill = $primary_500; }

class card-body {
    direction = "vertical";
    align-items = "stretch";
    padding = 8px;
}

class card-cover {
    aspect-ratio = 1;
    border-radius = 4px;
    texture-fit = "cover";
}

class card-name {
    margin-top = 8px;
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class card-meta {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    truncate = true;
}

class sk-card-name { margin-top = 8px; height = 14px; width = 80%; }
class sk-card-meta { margin-top = 6px; height = 10px; width = 40%; }

// ── Folder row ─────────────────────────────────────────────────────────────────────────────

class folder {
    direction = "vertical";
    align-items = "stretch";
}

class folder-head {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 12px;
    padding = 8px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_100; };
    media[min-width = 640px] = { gap = 14px; padding-left = 10px; padding-right = 10px; };
}

class folder-tile {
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

class open {
    fill = $gold_10;
    border-color = $gold_45;
}

class folder-icon {
    font = "Heroicons";
    font-size = 20px;
    line-height = 0;
    font-color = $fog;
    state[group-hovered] = { font-color = $gold; };
}

class folder-name {
    grow = 1;
    min-width = 0px;
    font = "Golos-500";
    font-size = 14px;
    line-height = 1.375;
    font-color = $chalk;
    wrap = true;
    line-clamp = 2;
}

class folder-facts {
    shrink = 0;
    align-items = "center";
    gap = 10px;
}

class folder-count {
    font = "JetBrainsMono-400";
    font-size = 12.64px;
    font-color = $fog;
}

class folder-chevron {
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
}

class folder-children {
    direction = "vertical";
    align-items = "stretch";
    margin-left = 30px;
    padding-left = 4px;
    border-left = 1px;
    border-color = $gold_25;
    media[min-width = 640px] = { margin-left = 32px; padding-left = 8px; };
}

class folder-note {
    margin = 8px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class folder-failed {
    wrap = true;
    align-items = "center";
    gap = 8px;
    padding = 8px;
}

class small-button {
    min-height = 28px;
    padding-left = 8px;
    padding-right = 8px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}

class small-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}
