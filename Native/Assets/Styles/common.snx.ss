import "Assets/Styles/theme.snx.ss";

// What every page shares: Common.cs's button looks, eyebrows, fields and headings, as classes.

class icon {
    font = "Heroicons";
    font-color = $fog;
}

// A small square button around an icon that brightens with its button.
class icon-button {
    group = true;
    padding = 0px;
    border-radius = 4px;
    align-items = "center";
    justify = "center";
}

class icon-glyph {
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
}

class eyebrow {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    line-height = 1.4;
    letter-spacing = 0.13;
    text-transform = "uppercase";
    font-color = $fog;
}

// The body's leading-relaxed, for text in a mono eyebrow's look that isn't an .eyebrow on the web.
class relaxed {
    line-height = 1.625;
}

// <button class="primary"><label class="primary-text" …/></button>: a label can't inherit its button's colour.
class primary {
    direction = "horizontal";
    align-items = "center";
    justify = "center";
    gap = 6px;
    min-height = 44px;
    padding-left = 16px;
    padding-right = 16px;
    border-radius = 6px;
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
    state[disabled] = { opacity = 0.6; };
    media[min-width = 640px] = { min-height = 36px; };
}

class primary-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $white;
}

class quiet {
    group = true;
    direction = "horizontal";
    align-items = "center";
    justify = "center";
    gap = 6px;
    min-height = 44px;
    padding-left = 16px;
    padding-right = 16px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
    state[disabled] = { opacity = 0.6; };
    media[min-width = 640px] = { min-height = 36px; };
}

class quiet-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
}

class outline-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class danger {
    direction = "horizontal";
    align-items = "center";
    justify = "center";
    min-height = 44px;
    padding-left = 16px;
    padding-right = 16px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $ember;
    state[hovered] = { fill = $surface_200; };
    state[disabled] = { opacity = 0.6; };
    media[min-width = 640px] = { min-height = 36px; };
}

class danger-text {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $ember;
}

// @tailwindcss/forms' input: 16px text on a 24px line, 8px and 12px of padding, a 1px border
// (42px in all), the placeholder in fog.
class field {
    height = 42px;
    padding = 12px;
    font = "Golos-400";
    font-size = 16px;
    font-color = $chalk;
    placeholder-color = $fog;
    fill = $dark_0;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    state[focused] = { border-color = $primary_0; };
}

class field-full {
    width = 100%;
}

class h1 {
    font = "Unbounded-300";
    font-size = 18px;
    line-height = 1.25;
    letter-spacing = -0.025;
    font-color = $chalk;
    wrap = true;
    media[min-width = 640px] = { font-size = 24px; };
}

class prose {
    font = "Golos-400";
    font-size = 16px;
    line-height = 1.625;
    font-color = $fog;
    wrap = true;
    max-width = 512px;
}

class prose-sm {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.43;
    font-color = $fog;
    wrap = true;
    max-width = 512px;
}

class note {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
    wrap = true;
}

class note-failed {
    font-color = $ember;
}

// A page's column: Common.Page.
class page {
    direction = "vertical";
    align-items = "stretch";
    gap = 24px;
    padding = 16px;
    media[min-width = 640px] = { gap = 36px; padding = 24px; padding-bottom = 112px; };
}

// A scroller that fills the page frame.
class page-scroll {
    grow = 1;
    min-height = 0px;
    direction = "vertical";
    align-items = "stretch";
    overflow-y = "scroll";
}

class link-text {
    state[hovered] = { underline = true; font-color = $chalk; };
}

class inline-link {
    font-size = 14px;
    line-height = 1.4286;
    font-color = $primary_500;
    state[hovered] = { underline = true; };
}

class skeleton {
    fill = $surface_100;
    border-radius = 4px;
}

class mono {
    font = "JetBrainsMono-400";
}

// Solid source badges: they sit over artwork.
class badge {
    direction = "horizontal";
    align-items = "center";
    padding-left = 6px;
    padding-right = 6px;
    border-radius = 9999px;
}

class badge-text {
    font = "JetBrainsMono-400";
    font-size = 9.6px;
    letter-spacing = 0.09;
    font-color = $dark_0;
}

class badge-gold { fill = $gold; }
class badge-ember { fill = $ember; }
class badge-deezer { fill = $deezer; }
class badge-primary { fill = $primary_0; }
class badge-fog { fill = $fog; }
