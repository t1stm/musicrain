import "Assets/Styles/common.snx.ss";
import "Markup/Shared/Shared.snx.ss";

// Pages.cs: the pages whose bodies are rows and cards.

class placeholder {
    font-color = $fog;
    font-size = 14px;
    line-height = 1.4286;
    margin = 24px;
}

// The page itself scrolls. Most pages centre a column of at most 1024px in it.
class page {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    overflow-y = "scroll";
    gap = 24px;
    padding = 16px;
    media[min-width = 640px] = { gap = 36px; padding = 24px; padding-bottom = 112px; };
}

class centered {
    align-items = "center";
}

// A hero bleeds to the page's edges: no padding of its own.
class page-flush {
    padding = 0px;
    padding-bottom = 24px;
    gap = 24px;
    media[min-width = 640px] = { padding = 0px; padding-bottom = 112px; gap = 32px; };
}

class page-rooms {
    gap = 20px;
    media[min-width = 640px] = { gap = 24px; padding = 32px; padding-bottom = 128px; };
}

// The list of rooms: gap-6, sm:gap-8. (The room itself keeps page-rooms' gap-5, sm:gap-6.)
class page-rooms-list {
    gap = 24px;
    media[min-width = 640px] = { gap = 32px; };
}

class page-rows {
    padding-left = 8px;
    padding-right = 8px;
    padding-top = 24px;
    gap = 32px;
    media[min-width = 640px] = { padding-left = 32px; padding-right = 32px; gap = 32px; };
}

class page-column {
    width = 100%;
    max-width = 1024px;
    direction = "vertical";
    align-items = "stretch";
    gap = 24px;
    media[min-width = 640px] = { gap = 36px; };
}

// Playlists caps the page itself at max-w-5xl, padding inside the cap: the column is narrower.
class playlists-column {
    max-width = 992px;
    media[min-width = 640px] = { max-width = 976px; };
}

class page-column-tight {
    gap = 20px;
    media[min-width = 640px] = { gap = 24px; };
}

class title-block {
    direction = "vertical";
    align-items = "stretch";
}

class page-title {
    margin-top = 8px;
    font = "Unbounded-300";
    font-size = 20px;
    line-height = 1.25;
    letter-spacing = -0.025;
    font-color = $chalk;
    wrap = true;
    media[min-width = 640px] = { font-size = 30px; };
}

class hint-title {
    margin-top = 8px;
}

class hint-text {
    margin-top = 8px;
}

class pick-hint {
    direction = "vertical";
    align-items = "stretch";
    padding = 16px;
    media[min-width = 640px] = { padding = 24px; };
}

class section {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
}

class section-roomy {
    gap = 16px;
}

class rows {
    direction = "vertical";
    align-items = "stretch";
}

class rows-inset {
    padding-left = 8px;
    padding-right = 8px;
    media[min-width = 640px] = { padding-left = 32px; padding-right = 32px; };
}

class cards {
    gap = 12px;
    min-column = 152;
}

class inline-strong {
    font = "Golos-600";
}

// ── Album and playlist hero ────────────────────────────────────────────────────────────────

class hero {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    overflow = "hidden";
}

class hero-cover {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    texture-fit = "cover";
    blur = 2;
}

class hero-shade {
    // Over the cover however late its texture arrives: a loaded image re-queues behind nothing.
    z-index = 1;
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    fill = $dark_0_74;
}

class hero-body {
    z-index = 2;
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    padding = 16px;
    media[min-width = 640px] = { padding = 32px; };
}

class hero-title {
    font = "Unbounded-200";
    font-size = 20px;
    line-height = 1.4;
    letter-spacing = -0.025;
    font-color = $chalk;
    wrap = true;
    media[min-width = 640px] = { font-size = 30px; line-height = 1.2; };
}

class hero-credit {
    wrap = true;
    align-items = "center";
}

class hero-actions {
    wrap = true;
    align-items = "center";
    gap = 8px;
    margin-top = 8px;
}

// min-h-9 px-3 py-1.5
class hero-button {
    min-height = 36px;
    padding-left = 12px;
    padding-right = 12px;
    media[min-width = 640px] = { min-height = 36px; };
}

// ── Artist tabs ────────────────────────────────────────────────────────────────────────────

class tabs {
    padding = 4px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    overflow-x = "scroll";
    scroll-x-requires-shift = true;
    scrollbar = false;
    // sm:w-fit in a page-column, whose children have margin-inline: auto: centred.
    media[min-width = 640px] = { align-self = "center"; };
}

class tab {
    grow = 1;
    min-height = 40px;
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-radius = 6px;
    media[min-width = 640px] = { grow = 0; };
}

class tab-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class picked {
    fill = $primary_600;
    font-color = $white;
}

// ── History ────────────────────────────────────────────────────────────────────────────────

class history-row {
    align-items = "center";
    gap = 4px;
    media[min-width = 640px] = { gap = 8px; };
}

class history-at {
    width = 44px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class history-track {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

// ── Rooms ──────────────────────────────────────────────────────────────────────────────────

class rooms-head {
    align-items = "end";
    justify = "between";
    gap = 16px;
}

class rooms-title {
    font = "Unbounded-200";
    font-size = 20px;
    line-height = 1.4;
    letter-spacing = -0.025;
    font-color = $chalk;
    media[min-width = 640px] = { font-size = 24px; line-height = 1.3333; };
}

// items-baseline with the title: the eyebrow's baseline sits this far above the title's box.
class rooms-live {
    margin-bottom = 3px;
}

class panel-card {
    direction = "vertical";
    align-items = "stretch";
    padding = 16px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
}

class card-eyebrow {
    margin-bottom = 12px;
}

class card-error {
    margin-top = 8px;
}

class start-row {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    media[min-width = 640px] = { direction = "horizontal"; };
}

class start-field {
    grow = 1;
    min-width = 0px;
    height = 44px;
}

class filter-field {
    max-width = 448px;
}

class room-group {
    direction = "vertical";
    align-items = "stretch";
}

// h2.mb-1. A wrapper, because a host's class on a component tag isn't styled by the host's sheet.
class group-head {
    direction = "vertical";
    align-items = "stretch";
    margin-bottom = 4px;
}

class room-aside {
    margin-bottom = 8px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class room-row {
    align-items = "center";
    gap = 12px;
    padding-top = 12px;
    padding-bottom = 12px;
}

class ruled {
    border-top = 1px;
    border-color = $haze;
}

class room-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class room-name {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class unnamed {
    font-color = $fog;
}

class room-description {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class room-id {
    visible = false;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $gold;
    media[min-width = 640px] = { visible = true; };
}

class join {
    min-height = 44px;
    min-width = 44px;
    shrink = 0;
    padding-left = 12px;
    padding-right = 12px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}

class join-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class room-message {
    direction = "vertical";
    align-items = "stretch";
    max-width = 448px;
}

class room-message-title {
    margin-bottom = 8px;
    font = "Unbounded-200";
    font-size = 20px;
    line-height = 1.4;
    font-color = $chalk;
    wrap = true;
}

class room-message-action {
    margin-top = 16px;
    align-self = "start";
}

class name-form {
    margin-top = 16px;
    direction = "vertical";
    align-items = "stretch";
    gap = 12px;
}

class name-actions {
    align-items = "center";
    gap = 16px;
}

class room-now {
    align-items = "center";
    gap = 16px;
}

class room-cover {
    width = 64px;
    height = 64px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
    media[min-width = 640px] = { width = 80px; height = 80px; };
}

class room-now-words {
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class room-now-name {
    font = "Unbounded-400";
    font-size = 18px;
    line-height = 1.5556;
    font-color = $chalk;
    truncate = true;
}

class up-row {
    align-items = "center";
    gap = 12px;
    padding-top = 8px;
    padding-bottom = 8px;
}

class up-number {
    width = 20px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class up-cover {
    width = 36px;
    height = 36px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class up-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class up-name {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}
