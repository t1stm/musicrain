import "Markup/Pages/Pages.snx.ss";

// routes/(app)/admin and the staff gate.

class gate-line {
    max-width = 448px;
}

class checking {
    direction = "vertical";
    align-items = "start";
}

class sk-heading { width = 128px; height = 28px; }
class sk-line { margin-top = 16px; width = 288px; max-width = 100%; height = 16px; }

class mono-chalk {
    font = "JetBrainsMono-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class admin-column {
    width = 100%;
    max-width = 1152px;
    direction = "vertical";
    align-items = "stretch";
}

class admin-heading {
    font = "Unbounded-300";
    font-size = 18px;
    line-height = 1.25;
    letter-spacing = -0.025;
    font-color = $chalk;
    media[min-width = 640px] = { font-size = 24px; };
}

class lead { margin-top = 8px; }
class below { margin-bottom = 16px; }
class below-small { margin-bottom = 10px; }
class below-large { margin-bottom = 24px; }
class spaced { margin-top = 24px; }
class spaced-small { margin-top = 12px; }
class narrow { max-width = 512px; }
class grows { grow = 1; min-width = 0px; }
class start { align-self = "start"; }
class chalk { font-color = $chalk; }
class fog { font-color = $fog; }
class strong { font = "Golos-600"; }
class plain-case { text-transform = "none"; }
class mono-xs { font-size = 12px; }

class small-note {
    font = "Golos-400";
    font-size = 13px;
    line-height = 1.5;
    font-color = $fog;
    wrap = true;
}

class small-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

class small-ember {
    max-width = 256px;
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

// ── Key form ───────────────────────────────────────────────────────────────────────────────

class key-form {
    max-width = 448px;
    direction = "vertical";
    align-items = "stretch";
}

class key-fields {
    margin-top = 24px;
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
}

class key-head {
    align-items = "end";
    justify = "between";
    gap = 12px;
}

class key-area {
    height = 78px;
    font = "JetBrainsMono-400";
}

class key-aside {
    margin-top = 24px;
}

// ── Shell ──────────────────────────────────────────────────────────────────────────────────

class admin {
    gap = 40px;
}

class admin-nav {
    width = 100%;
    direction = "vertical";
    align-items = "stretch";
    media[min-width = 640px] = { width = 192px; shrink = 0; };
}

class narrow-hidden {
    visible = false;
    media[min-width = 640px] = { visible = true; };
}

class narrow-only {
    media[min-width = 640px] = { visible = false; };
}

class wide-only {
    visible = false;
    media[min-width = 640px] = { visible = true; };
}

class nav-list {
    margin-top = 16px;
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-color = $haze;
    media[min-width = 640px] = { margin-top = 24px; border-top = 0px; };
}

class nav-item {
    direction = "vertical";
    align-items = "stretch";
    border-bottom = 1px;
    border-color = $haze;
    media[min-width = 640px] = { border-bottom = 0px; };
}

class wide-item {
    visible = false;
    media[min-width = 640px] = { visible = true; };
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
    state[hovered] = { fill = $surface_100; };
    media[min-width = 640px] = { min-height = 36px; padding-left = 12px; padding-right = 12px; };
}

class open {
    media[min-width = 640px] = { fill = $surface_100; };
}

class nav-label {
    font = "Golos-400";
    font-size = 16px;
    font-color = $chalk;
    media[min-width = 640px] = { font-size = 14px; line-height = 1.4286; font-color = $fog; };
}

class nav-chevron {
    margin-left = "auto";
    shrink = 0;
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
}

// sm:px-3 on the web's h2; a label has no padding, so a margin.
class services-head {
    margin-top = 24px;
    margin-bottom = 4px;
    media[min-width = 640px] = { margin-left = 12px; };
}

// The second list sits right under its heading: no mt like the first one's.
class services-list {
    margin-top = 0px;
    media[min-width = 640px] = { margin-top = 0px; };
}

class dot {
    width = 6px;
    height = 6px;
    shrink = 0;
    border-radius = 9999px;
    fill = $primary_0;
}

class down { fill = $ember; }

class service-name {
    min-width = 0px;
    truncate = true;
}

class service-line {
    margin-left = "auto";
    min-width = 0px;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
}

class services-empty {
    margin-top = 8px;
    margin-bottom = 8px;
    media[min-width = 640px] = { margin-left = 12px; };
}

class admin-body {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class admin-up {
    align-self = "start";
    direction = "horizontal";
    align-items = "center";
    gap = 4px;
    margin-bottom = 12px;
    min-height = 44px;
    padding-left = 0px;
    padding-right = 8px;
}

class feed-card {
    direction = "vertical";
    align-items = "stretch";
    margin-bottom = 20px;
    padding-top = 6px;
    padding-bottom = 6px;
    padding-left = 0px;
    padding-right = 0px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    overflow = "hidden";
    state[hovered] = { border-color = $surface_300; };
}

class feed-head {
    align-items = "center";
    padding-left = 12px;
    padding-right = 12px;
    padding-bottom = 2px;
}

class feed-preview {
    height = 60px;
    direction = "vertical";
    align-items = "stretch";
    overflow = "hidden";
}

class feed-line {
    shrink = 0;
    min-width = 0px;
    align-items = "center";
    gap = 4px;
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 2px;
    padding-bottom = 2px;
}

// The empty feed's line: feed-line's inset as margins, since a label has no padding.
class feed-note {
    margin-left = 12px;
    margin-right = 12px;
    margin-top = 2px;
    margin-bottom = 2px;
}

class feed-target {
    min-width = 112px;
}

class feed-path {
    shrink = 1;
    min-width = 0px;
    font-color = $chalk;
    truncate = true;
}

class feed-box {
    padding-top = 6px;
    padding-bottom = 6px;
}

class admin-section {
    direction = "vertical";
    align-items = "stretch";
}

class admin-bar {
    wrap = true;
    align-items = "center";
    gap = 8px;
}

// ── Tables, cards and buttons ──────────────────────────────────────────────────────────────

class boxed {
    direction = "vertical";
    align-items = "stretch";
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    overflow-x = "scroll";
    // As overflow-x-auto in a browser: the wheel scrolls the page, Shift+wheel the table.
    scroll-x-requires-shift = true;
}

class boxed-text {
    margin = 16px;
}

class raw {
    max-height = 512px;
    padding = 12px;
    overflow-y = "scroll";
}

class table {
    min-width = 0px;
}

class th {
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 8px;
    padding-bottom = 8px;
    direction = "vertical";
}

class cell {
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 8px;
    padding-bottom = 8px;
    direction = "vertical";
    align-items = "stretch";
    border-top = 1px;
    border-color = $haze;
}

class cell-actions {
    direction = "horizontal";
    align-items = "start";
}

class cell-text {
    font = "Golos-400";
    font-size = 13px;
    font-color = $chalk;
}

class cell-mono {
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class wrapping {
    wrap = true;
}

class table-head {
    margin-bottom = 8px;
}

class cards-row {
    margin-bottom = 16px;
    wrap = true;
    gap = 10px;
}

class stat-card {
    min-width = 96px;
    direction = "vertical";
    align-items = "stretch";
    padding-left = 14px;
    padding-right = 14px;
    padding-top = 10px;
    padding-bottom = 10px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
}

class stat-value {
    font = "JetBrainsMono-400";
    font-size = 18px;
    line-height = 1.25;
    font-color = $chalk;
}

class stat-label {
    margin-top = 2px;
}

class stat-bar {
    margin-top = 6px;
    height = 4px;
    border-radius = 9999px;
    fill = $haze;
    overflow = "hidden";
}

class stat-fill {
    height = 100%;
    fill = $primary_0;
}

class actions {
    wrap = true;
    align-items = "start";
}

class action {
    direction = "vertical";
    align-items = "start";
}

class action-error {
    margin-top = 2px;
    margin-bottom = 2px;
}

class admin-button {
    group = true;
    min-height = 28px;
    margin-right = 4px;
    margin-bottom = 2px;
    padding-left = 10px;
    padding-right = 10px;
    border-radius = 4px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { border-color = $fog; };
    state[disabled] = { opacity = 0.4; };
}

class danger-button {
    state[hovered] = { border-color = $ember; };
}

class admin-button-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
}

class admin-field {
    min-height = 36px;
    max-width = 448px;
}

class chip-outline {
    align-self = "start";
    padding-left = 8px;
    padding-right = 8px;
    border-radius = 9999px;
    border-width = 1px;
    border-color = $haze;
}

class downloaded {
    align-items = "center";
    gap = 6px;
}

class warning {
    margin-bottom = 16px;
    max-width = 672px;
    padding = 12px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $ember_45;
}

// text-081 leading-normal text-ember: the whole box wide, unlike small-ember's 256px.
class warning-text {
    font = "Golos-400";
    font-size = 13px;
    line-height = 1.5;
    font-color = $ember;
    wrap = true;
}

// ── Overview, service ──────────────────────────────────────────────────────────────────────

class service-grid {
    margin-top = 24px;
    gap = 10px;
}

class service-card {
    direction = "vertical";
    align-items = "stretch";
    justify = "start";
    gap = 4px;
    padding = 14px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
    state[hovered] = { border-color = $surface_300; };
}

class service-card-head {
    align-items = "center";
    gap = 8px;
}

class service-card-name {
    font = "Golos-400";
    font-size = 15px;
    font-color = $chalk;
}

class service-permission {
    margin-left = "auto";
}

class service-title {
    wrap = true;
    align-items = "end";
    column-gap = 12px;
}

class service-status {
    margin-top = 4px;
    wrap = true;
    align-items = "center";
    gap = 4px;
}

class service-tabs {
    margin-top = 16px;
    margin-bottom = 16px;
    gap = 4px;
    border-bottom = 1px;
    border-color = $haze;
}

class service-tab {
    padding-left = 10px;
    padding-right = 10px;
    padding-top = 6px;
    padding-bottom = 6px;
    border-bottom = 2px;
    border-color = #00000000;
}

class on {
    border-color = $primary_0;
    font-color = $chalk;
}

class service-tab-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class sk-card { width = 100%; max-width = 448px; height = 64px; }
class sk-table { margin-top = 16px; width = 100%; height = 160px; }
class sk-pads { width = 100%; height = 44px; }

// ── Cache browser and checks ───────────────────────────────────────────────────────────────

class browse-bar {
    margin-bottom = 10px;
    wrap = true;
    align-items = "center";
    gap = 10px;
}

class browse-search {
    grow = 1;
    basis = 256px;
    gap = 8px;
}

class pager {
    shrink = 0;
    align-items = "center";
}

class pager-text {
    margin-left = 6px;
    margin-right = 6px;
}

class check-row {
    direction = "horizontal";
    align-items = "center";
    gap = 6px;
    padding = 0px;
}

class check-box {
    width = 16px;
    height = 16px;
    shrink = 0;
    align-items = "center";
    justify = "center";
    border-radius = 3px;
    border-width = 1px;
    border-color = $haze;
    fill = $dark_0;
}

class checked { fill = $primary_600; }

class check-tick {
    font = "Heroicons";
    font-size = 12px;
    line-height = 0;
    font-color = $white;
}

class check-label {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
}

// ── Library ────────────────────────────────────────────────────────────────────────────────

class batch {
    margin-bottom = 10px;
    direction = "vertical";
    align-items = "stretch";
    padding = 14px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_0;
}

class batch-buttons {
    margin-top = 10px;
    wrap = true;
    align-items = "center";
}

class single-edit {
    direction = "vertical";
    align-items = "stretch";
    padding-top = 4px;
    padding-bottom = 4px;
}

class song-fields {
    wrap = true;
    gap = 14px;
}

class song-field {
    direction = "vertical";
    align-items = "stretch";
}

class field-label {
    margin-bottom = 4px;
}

class edit-box {
    width = 256px;
    min-height = 36px;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
}

class edit-area {
    height = 78px;
}

class mixed {
    border-color = $fog;
}

class hint {
    max-width = 256px;
    wrap = true;
}

// ── Bot ────────────────────────────────────────────────────────────────────────────────────

class status-row {
    wrap = true;
    align-items = "center";
    gap = 8px;
    padding-left = 12px;
    padding-right = 12px;
    padding-top = 8px;
    padding-bottom = 8px;
}

class ruled {
    border-top = 1px;
    border-color = $haze;
}

class status-name {
    min-width = 112px;
    font = "Golos-600";
    font-size = 13px;
    font-color = $chalk;
}

// A wrapper: a host's class on a component tag isn't styled by the host's sheet.
class status-select {
    min-width = 128px;
    direction = "vertical";
    align-items = "stretch";
}

class status-field {
    min-width = 128px;
    max-width = 320px;
    grow = 1;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
}

class full-row {
    width = 100%;
    max-width = 100000px;
}

// ── Staff ──────────────────────────────────────────────────────────────────────────────────

class key-waiting {
    margin-top = 24px;
    max-width = 576px;
    gap = 12px;
    padding = 12px;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
}

class key-icon {
    margin-top = 2px;
    shrink = 0;
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $chalk;
}

class legend {
    margin-top = 28px;
    max-width = 768px;
    column-gap = 32px;
    row-gap = 10px;
}

class legend-row {
    gap = 12px;
}

class legend-name {
    width = 72px;
    shrink = 0;
    font = "JetBrainsMono-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}

class members {
    margin-top = 32px;
    max-width = 768px;
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
}

class member {
    direction = "vertical";
    align-items = "stretch";
    padding-top = 10px;
    padding-bottom = 10px;
    border-top = 1px;
    border-color = $haze;
}

class member-strip {
    direction = "vertical";
    align-items = "stretch";
    gap = 8px;
    media[min-width = 640px] = { direction = "horizontal"; align-items = "center"; };
}

class channels {
    padding-bottom = 8px;
}

class member-who {
    grow = 1;
    min-width = 0px;
    direction = "vertical";
    align-items = "stretch";
}

class member-name {
    font = "Golos-400";
    font-size = 15px;
    line-height = 1.375;
    font-color = $chalk;
    truncate = true;
}

class pads {
    align-items = "end";
    gap = 6px;
    media[min-width = 640px] = { gap = 8px; };
}

class channel {
    grow = 1;
    direction = "vertical";
    align-items = "center";
    justify = "end";
    media[min-width = 640px] = { grow = 0; width = 44px; };
}

class channel-letter {
    font = "JetBrainsMono-400";
    font-size = 9.92px;
    line-height = 1.25;
    font-color = $fog;
}

class pad-tip {
    grow = 1;
    media[min-width = 640px] = { grow = 0; };
}

class pad {
    grow = 1;
    height = 44px;
    padding = 0px;
    border-radius = 4px;
    border-width = 1px;
    border-color = $haze;
    fill = $dark_0;
    state[hovered] = { border-color = $primary_0; };
    media[min-width = 640px] = { grow = 0; width = 44px; };
}

class lit {
    fill = $primary_600;
    border-color = $primary_0;
}

class fixed {
    opacity = 0.45;
    cursor = "default";
}

class pending {
    position = "absolute";
    top = 4px;
    right = 4px;
    width = 6px;
    height = 6px;
    border-radius = 9999px;
}

class pending-on { fill = $chalk; }
class pending-off { fill = $primary_200; }

class member-acts {
    shrink = 0;
    justify = "end";
    gap = 6px;
    media[min-width = 640px] = { width = 176px; };
}

class small {
    min-height = 36px;
    padding-left = 12px;
    padding-right = 12px;
}

class text-button {
    group = true;
    min-height = 44px;
    padding-left = 12px;
    padding-right = 12px;
    border-radius = 6px;
    state[hovered] = { fill = $surface_200; };
    media[min-width = 640px] = { min-height = 36px; };
}

class member-confirm {
    direction = "vertical";
    align-items = "stretch";
    padding-top = 12px;
}

class confirm-text {
    margin-top = 4px;
    margin-bottom = 12px;
}

class member-note {
    margin-top = 8px;
}

class promote {
    margin-top = 36px;
    max-width = 448px;
    direction = "vertical";
    align-items = "stretch";
}

class promote-form {
    margin-top = 12px;
    direction = "vertical";
    align-items = "stretch";
    gap = 6px;
}

// ── Ask ────────────────────────────────────────────────────────────────────────────────────

class ask {
    direction = "vertical";
    align-items = "stretch";
    padding = 20px;
    media[min-width = 640px] = { padding = 24px; };
}

class ask-message {
    font = "Golos-400";
    font-size = 15px;
    line-height = 1.625;
    font-color = $chalk;
    wrap = true;
}

class ask-label {
    margin-top = 16px;
}

class ask-field {
    margin-top = 6px;
    min-height = 44px;
    font = "JetBrainsMono-400";
    media[min-width = 640px] = { min-height = 36px; };
}

class ask-buttons {
    margin-top = 20px;
    justify = "end";
    gap = 8px;
}

class tooltip-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}
