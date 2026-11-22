import "Assets/Styles/common.snx.ss";
import "Markup/Shared/Shared.snx.ss";

class shell {
    width = 100%;
    height = 100%;
    direction = "vertical";
    align-items = "stretch";
    fill = $surface_0;
}

// Where pages go: the rest of the window under the header, inset and rounded. It stops where the
// bar starts on a phone; the floating bar sits over it on anything wider.
class page-frame {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class page-box {
    grow = 1;
    min-height = 0px;
    margin = 8px;
    margin-top = 0px;
    direction = "vertical";
    align-items = "stretch";
    border-radius = 8px;
    fill = $dark_0;
    overflow = "hidden";
}

// A dock open beside the page, from lg up.
class page-docked {
    margin-right = 396px;
}

class placeholder {
    font-color = $fog;
    font-size = 14px;
    line-height = 1.4286;
    margin = 24px;
}

// ── The dock sheet ─────────────────────────────────────────────────────────────────────────

class sheet-shade {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    padding = 0px;
    fill = $dark_0_60;
    z-index = 300;
    cursor = "default";
}

class sheet {
    position = "absolute";
    right = 8px;
    bottom = 80px;
    width = 380px;
    direction = "vertical";
    align-items = "stretch";
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100_95;
    background-blur = { method = dual_kawase; strength = 5; };
    overflow = "hidden";
    z-index = 300;
}

class phone {
    left = 8px;
    right = 8px;
    bottom = 8px;
    width = "auto";
    height = 75%;
}

class sheet-tabs {
    shrink = 0;
    border-bottom = 1px;
    border-color = $haze;
}

class sheet-tab {
    grow = 1;
    min-height = 44px;
    padding-left = 12px;
    padding-right = 12px;
    align-items = "center";
    justify = "center";
}

// Pressed or current: the surface only. The web's class:text-chalk loses to the text-fog beside
// it (Tailwind emits text-fog later), so the label stays fog there; this matches what it shows.
class on {
    fill = $surface_200;
}

class sheet-tab-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class sheet-body {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    padding-left = 12px;
    padding-right = 12px;
    padding-bottom = 12px;
}

// ── Chat ───────────────────────────────────────────────────────────────────────────────────

class chat {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class chat-alone {
    grow = 1;
    direction = "vertical";
    align-items = "start";
    justify = "center";
    gap = 16px;
    padding = 16px;
}

class chat-title {
    font = "Unbounded-400";
    font-size = 16px;
    font-color = $chalk;
}

class chat-log {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    gap = 12px;
    padding-top = 12px;
    padding-bottom = 12px;
    padding-right = 4px;
    overflow-y = "scroll";
}

class chat-system {
    align-items = "center";
    gap = 4px;
}

class chat-system-text {
    grow = 1;
    min-width = 0px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    wrap = true;
}

class chat-line {
    direction = "vertical";
    align-items = "stretch";
}

class chat-head {
    align-items = "center";
    gap = 4px;
}

class chat-name {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $primary_500;
}

class chat-at {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
}

class chat-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    wrap = true;
}

class chat-compose {
    gap = 8px;
    padding-top = 12px;
    border-top = 1px;
    border-color = $haze;
}

class chat-field {
    grow = 1;
    min-width = 0px;
}

// ── Queue ──────────────────────────────────────────────────────────────────────────────────

class queue {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class queue-empty {
    wrap = true;
    align-items = "center";
    margin-top = 16px;
    min-width = 0px;
}

class queue-eyebrow {
    margin-bottom = 8px;
}

class queue-now {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    padding-top = 12px;
    padding-bottom = 12px;
}

class now-row {
    align-items = "center";
    gap = 12px;
}

class now-cover {
    width = 56px;
    height = 56px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class now-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class now-name {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class now-credit {
    min-width = 0px;
    align-items = "center";
}

class queue-source {
    shrink = 0;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class now-progress {
    margin-top = 8px;
    height = 1px;
    fill = $haze;
    overflow = "hidden";
}

class now-bar {
    height = 100%;
    fill = $primary_500;
}

class queue-next-section {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-color = $haze;
    padding-top = 12px;
    padding-bottom = 12px;
}

class queue-next {
    grow = 1;
    min-height = 0px;
    align-items = "stretch";
    gap = 4px;
    padding-right = 4px;
    overflow-y = "scroll";
}

class queue-row {
    group = true;
    direction = "horizontal";
    align-items = "center";
    gap = 8px;
    padding-left = 4px;
    padding-right = 4px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-radius = 5px;
    state[hovered] = { fill = $surface_0; };
    state[pressed] = { fill = $surface_200; };
}

class dragging {
    fill = $surface_200;
}

class drop-before {
    border-color = $primary_0;
    border-top = 2px;
}

class drop-after {
    border-color = $primary_0;
    border-bottom = 2px;
}

class queue-number {
    width = 16px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
    text-align = "end";
}

class queue-cover {
    width = 36px;
    height = 36px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class queue-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class queue-name {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class queue-remove {
    width = 36px;
    height = 36px;
    shrink = 0;
    padding = 0px;
    border-radius = 4px;
    opacity = 0;
    state[group-hovered] = { opacity = 1; };
    state[hovered] = { opacity = 1; fill = $surface_200; };
}

class queue-remove-text {
    font = "Golos-400";
    font-size = 16px;
    font-color = $fog;
}

class queue-more {
    min-height = 36px;
    padding-left = 8px;
    padding-right = 8px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}

class queue-small-eyebrow {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    letter-spacing = 0.13;
    text-transform = "uppercase";
    font-color = $fog;
}

class queue-saved {
    font-color = $primary_500;
    truncate = true;
}

class queue-played {
    shrink = 0;
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-color = $haze;
    padding-top = 12px;
    padding-bottom = 12px;
}

class queue-played-toggle {
    group = true;
    direction = "horizontal";
    justify = "between";
    align-items = "center";
    padding = 0px;
}

class queue-played-list {
    direction = "vertical";
    align-items = "stretch";
    margin-top = 8px;
    max-height = 112px;
    gap = 4px;
    overflow-y = "scroll";
}

class played-row {
    align-items = "center";
    gap = 8px;
    padding = 4px;
}

class played-name {
    grow = 1;
    min-width = 0px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class queue-error {
    margin-top = 8px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $ember;
    wrap = true;
}

class queue-foot {
    shrink = 0;
    align-items = "center";
    gap = 8px;
    padding-top = 12px;
    border-top = 1px;
    border-color = $haze;
}

class queue-summary {
    grow = 1;
    min-width = 0px;
    align-items = "center";
    gap = 4px;
    truncate = true;
    margin-right = "auto";
}

class queue-name-field {
    grow = 1;
    min-width = 0px;
    font-size = 12px;
    line-height = 1.3333;
}

class small-button {
    min-height = 36px;
    padding-left = 8px;
    padding-right = 8px;
    border-radius = 5px;
    border-width = 1px;
    border-color = $haze;
    group = true;
    state[hovered] = { fill = $surface_200; };
    state[disabled] = { opacity = 0.6; };
}

class small-primary {
    border-width = 0px;
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
}

class small-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class small-text-white {
    font-color = $white;
}

class small-text-quiet {
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
}

// ── Skip notice ────────────────────────────────────────────────────────────────────────────

class skip-eyebrow {
    font-color = $ember;
}

class skip-list {
    direction = "vertical";
    align-items = "stretch";
    margin-bottom = 24px;
    max-height = 288px;
    overflow-y = "scroll";
}

class skip-row {
    align-items = "center";
    gap = 12px;
    padding-top = 8px;
    padding-bottom = 8px;
}

class ruled {
    border-top = 1px;
    border-color = $haze;
}

class skip-cover {
    width = 44px;
    height = 44px;
    shrink = 0;
    border-radius = 4px;
    texture-fit = "cover";
}

class skip-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class skip-name {
    font = "Golos-500";
    font-size = 14px;
    line-height = 1.375;
    font-color = $chalk;
    wrap = true;
    line-clamp = 2;
}

class skip-credit {
    font = "Golos-400";
    font-size = 12.64px;
    font-color = $fog;
    truncate = true;
}

class skip-reason {
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $ember_45;
}

class skip-reason-text {
    font = "JetBrainsMono-400";
    font-size = 9.6px;
    letter-spacing = 0.09;
    text-transform = "uppercase";
    font-color = $ember;
}
