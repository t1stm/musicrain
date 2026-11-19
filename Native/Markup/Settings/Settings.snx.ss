import "Markup/Pages/Pages.snx.ss";

// routes/(app)/settings.

class settings {
    width = 100%;
    max-width = 896px;
    gap = 40px;
}

class settings-nav {
    width = 100%;
    direction = "vertical";
    align-items = "stretch";
    media[min-width = 640px] = { width = 176px; shrink = 0; };
}

class nav-list {
    margin-top = 16px;
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-color = $haze;
    media[min-width = 640px] = { margin-top = 24px; border-top = 0px; };
}

class nav-row {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "start";
    gap = 12px;
    min-height = 48px;
    padding-left = 4px;
    padding-right = 4px;
    border-radius = 6px;
    border-bottom = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_100; };
    media[min-width = 640px] = { min-height = 40px; padding-left = 12px; padding-right = 12px; border-bottom = 0px; };
}

class open {
    fill = $surface_100;
    font-color = $chalk;
}

class nav-label {
    grow = 1;
    font = "Golos-400";
    font-size = 16px;
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
    media[min-width = 640px] = { font-size = 14px; line-height = 1.4286; };
}

class nav-summary {
    min-width = 0px;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class nav-chevron {
    shrink = 0;
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
}

class settings-body {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class settings-up {
    align-self = "start";
    direction = "horizontal";
    align-items = "center";
    gap = 4px;
    margin-bottom = 12px;
    min-height = 44px;
    padding-right = 8px;
    padding-left = 0px;
}

class category {
    direction = "vertical";
    align-items = "stretch";
}

class block {
    margin-top = 36px;
    direction = "vertical";
    align-items = "stretch";
    gap = 16px;
}

// A heading over a list of rows: no gap, the rows bring their own height.
class block-rows {
    gap = 0px;
}

class block-first {
    margin-top = 24px;
}

class block-tight {
    gap = 8px;
}

class block-12 {
    gap = 12px;
}

// The friends list: mt-7, rows with no gap.
class friends-list {
    margin-top = 28px;
    gap = 0px;
}

class lead {
    margin-top = 8px;
}

class narrow {
    max-width = 512px;
}

class chalk {
    font-color = $chalk;
}

class mono-note {
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class wraps {
    wrap = true;
}

// The bitrate scale's ends: font-mono text-[0.68rem] on the body's line.
class bar-end {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    line-height = 1.625;
    font-color = $fog;
}

// -mt-2: a note that belongs to the row above it.
class pull-up {
    margin-top = -8px;
}

class mono-text {
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class small-note {
    font = "Golos-400";
    font-size = 13px;
    line-height = 1.5;
    font-color = $fog;
    wrap = true;
}

class sign-in {
    margin-top = 24px;
    max-width = 384px;
    direction = "vertical";
    align-items = "stretch";
    gap = 12px;
}

class signed-in {
    margin-top = 24px;
    direction = "vertical";
    align-items = "start";
    gap = 16px;
}

class form {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    max-width = 384px;
}

class form-buttons {
    wrap = true;
    gap = 8px;
    margin-top = 4px;
}

// flex-1: equal shares, whatever the labels' widths.
class grows {
    grow = 1;
    basis = 0px;
}

// The account forms' field: text-sm, min-h-11 on a phone, its own 38px from sm up.
class settings-field {
    min-height = 44px;
    height = 44px;
    font-size = 14px;
    media[min-width = 640px] = { min-height = 0px; height = 38px; };
}

class start {
    align-self = "start";
}

class ember {
    fill = $ember;
    state[hovered] = { fill = $ember; };
}

class tall {
    min-height = 48px;
    media[min-width = 640px] = { min-height = 48px; };
}

class row-details {
    border-bottom = 1px;
    border-color = $haze;
}

class details-summary {
    direction = "horizontal";
    align-items = "center";
    justify = "between";
    gap = 12px;
    min-height = 48px;
    padding = 0px;
}

class details-body {
    padding-bottom = 16px;
}

class sync {
    margin-top = 12px;
    align-items = "center";
    gap = 6px;
}

class sync-wrap {
    wrap = true;
    column-gap = 12px;
    row-gap = 4px;
}

class sync-side {
    align-items = "center";
    gap = 6px;
}

class sync-icon {
    shrink = 0;
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
}

class sync-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class sync-switch {
    min-height = 44px;
    padding-left = 4px;
    padding-right = 4px;
    border-radius = 6px;
    media[min-width = 640px] = { min-height = 0px; };
}

class sync-link {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $primary_500;
    state[hovered] = { underline = true; };
}

class switch-row {
    direction = "horizontal";
    align-items = "center";
    justify = "between";
    gap = 16px;
    min-height = 44px;
    padding = 0px;
}

class switch-label {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class field-group {
    direction = "vertical";
    align-items = "stretch";
    gap = 6px;
}

class field-label {
    margin-bottom = 2px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class segments {
    gap = 4px;
    padding = 4px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
}

class faded {
    opacity = 0.6;
}

// min-h-11 at every width.
class segment {
    grow = 1;
    min-height = 44px;
    border-radius = 4px;
    padding = 0px;
}

class segment-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class picked {
    fill = $primary_600;
    font-color = $white;
}

class bars {
    height = 80px;
    align-items = "end";
    gap = 4px;
}

class bar-cell {
    grow = 1;
    height = 100%;
    align-items = "stretch";
}

class bar-button {
    grow = 1;
    direction = "vertical";
    align-items = "stretch";
    justify = "end";
    padding = 0px;
}

class bar {
    border-radius = 4px;
    fill = $surface_300;
}

class lit {
    fill = $primary_600;
}

// mt-1 under the bars: the group's 6px gap less 2.
class bar-ends {
    margin-top = -2px;
    justify = "between";
}

class confirm-box {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    padding = 12px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
}

class name-row {
    direction = "vertical";
    align-items = "stretch";
    gap = 12px;
    media[min-width = 640px] = { direction = "horizontal"; };
}

class name-field {
    min-height = 44px;
    height = 44px;
    font-size = 14px;
    media[min-width = 640px] = { max-width = 320px; grow = 1; };
}

class latency {
    align-items = "center";
    gap = 8px;
}

class step {
    group = true;
    width = 44px;
    height = 44px;
    padding = 0px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
}

class latency-field {
    width = 96px;
    height = 44px;
    font = "JetBrainsMono-400";
}

// ── Friends ────────────────────────────────────────────────────────────────────────────────

class friends-block {
    max-width = 448px;
    gap = 12px;
}

class code-left {
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $white;
    opacity = 0.8;
}

class code-field {
    grow = 1;
    min-width = 0px;
    min-height = 44px;
    height = 44px;
    font = "JetBrainsMono-400";
    font-size = 16px;
    placeholder-color = $surface_400;
}

class friend {
    direction = "vertical";
    align-items = "stretch";
    border-bottom = 1px;
    border-color = $haze;
}

class friend-confirm {
    direction = "vertical";
    align-items = "stretch";
    padding-top = 12px;
    padding-bottom = 12px;
}

class friend-warning {
    margin-top = 4px;
    margin-bottom = 12px;
}

class friend-row {
    min-height = 60px;
    align-items = "center";
    gap = 12px;
}

class initial {
    width = 36px;
    height = 36px;
    shrink = 0;
    align-items = "center";
    justify = "center";
    border-radius = 9999px;
    fill = $surface_200;
}

class initial-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $primary_500;
}

class small-initial {
    width = 24px;
    height = 24px;
}

class small-initial-text {
    font-size = 10px;
}

class friend-words {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class friend-name {
    font = "Golos-400";
    font-size = 15px;
    line-height = 1.375;
    font-color = $chalk;
    truncate = true;
}

class friend-sub {
    truncate = true;
    wrap = false;
}

class text-button {
    group = true;
    min-height = 44px;
    shrink = 0;
    padding-left = 10px;
    padding-right = 10px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_200; };
}

// ── Invite and accept gates ────────────────────────────────────────────────────────────────

class gate-card {
    direction = "vertical";
    align-items = "stretch";
}

class gate-top {
    justify = "between";
    gap = 12px;
}

class gate-title-top {
    margin-top = 12px;
    margin-bottom = 0px;
}

class gate-text-top {
    margin-top = 10px;
    margin-bottom = 0px;
}

class qr {
    margin-top = 16px;
    width = 232px;
    height = 232px;
    align-self = "center";
    border-radius = 6px;
}

class code {
    margin-top = 12px;
    font = "JetBrainsMono-400";
    font-size = 26px;
    line-height = 1.25;
    letter-spacing = 0.16;
    font-color = $chalk;
    text-align = "center";
    align-self = "center";
}

class code-small {
    margin-top = 8px;
    font-size = 22px;
    align-self = "start";
}

class spent {
    font-color = $surface_400;
}

class centered-text {
    margin-top = 4px;
    text-align = "center";
    align-self = "center";
}

class centered-self {
    align-self = "center";
    margin-top = 4px;
}

class joined {
    margin-top = 14px;
    direction = "vertical";
    align-items = "stretch";
    padding-top = 12px;
    border-top = 1px;
    border-color = $haze;
}

class joined-names {
    margin-top = 8px;
    wrap = true;
    column-gap = 14px;
    row-gap = 8px;
}

class joined-name {
    align-items = "center";
    gap = 6px;
}

class gate-buttons {
    margin-top = 16px;
    gap = 8px;
}
