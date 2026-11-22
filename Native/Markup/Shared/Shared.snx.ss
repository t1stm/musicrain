import "Assets/Styles/common.snx.ss";

// The small components every page shares: ArtistLink, WordRun, the gate dialog.

class artists {
    min-width = 0px;
    shrink = 1;
    align-items = "center";
}

class artist-link {
    padding = 0px;
    min-width = 0px;
    shrink = 1;
    direction = "horizontal";
    align-items = "center";
}

class artist-text {
    font = "Golos-400";
    font-size = 12.64px;
    font-color = $fog;
    truncate = true;
    min-width = 0px;
    shrink = 1;
}

class small {
    font-size = 12px;
    line-height = 1.3333;
}

class eyebrow-tone {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    letter-spacing = 0.13;
    text-transform = "uppercase";
}

class card {
    font-size = 14px;
    line-height = 1.4286;
}

// The roll's credit, under its title: text-base in fog.
// The phone bar's credit: 0.8125rem on text-xs's line.
class phone-tone {
    font-size = 13px;
    line-height = 1.3333;
}

class roll-tone {
    font-size = 16px;
}

// The full player's credit: 1rem in chalk, on the text-xs line its row sets (4/3).
class big {
    font-size = 16px;
    line-height = 1.3333;
    font-color = $chalk;
}

class run-word {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $fog;
}

class run-link {
    padding = 0px;
    direction = "horizontal";
    align-items = "center";
}

// <dialog class="gate">: the shade over everything, the card in the middle of it.
class gate-modal {
    position = "absolute";
    left = 0px;
    top = 0px;
    right = 0px;
    bottom = 0px;
    padding = 16px;
    background = #06060dd6;
    background-blur = { method = dual_kawase; strength = 2; };
}

class gate {
    direction = "vertical";
    align-items = "stretch";
    width = 100%;
    max-width = 448px;
    max-height = 100%;
    border-radius = 8px;
    border-width = 1px;
    border-color = $haze;
    fill = $surface_100;
    overflow = "hidden";
}

class gate-wide {
    max-width = 642px;
}

class gate-body {
    direction = "vertical";
    align-items = "stretch";
    padding = 20px;
    media[min-width = 640px] = { padding = 24px; };
}

class gate-eyebrow {
    margin-bottom = 12px;
}

class gate-title {
    font = "Unbounded-200";
    font-size = 20px;
    line-height = 1.4;
    font-color = $chalk;
    wrap = true;
    margin-bottom = 12px;
}

class gate-text {
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.625;
    font-color = $fog;
    wrap = true;
    margin-bottom = 16px;
}

class gate-action {
    media[min-width = 640px] = { align-self = "start"; };
}

// A section's head: an eyebrow and a rule to the edge.
class section-head {
    align-items = "center";
    gap = 12px;
}

class section-rule {
    grow = 1;
    height = 1px;
    fill = $haze;
}

class tone-gold { font-color = $gold; }
class tone-deezer { font-color = $deezer; }
class tone-primary { font-color = $primary_500; }
class tone-ember { font-color = $ember; }
class rule-gold { fill = $gold_35; }
class rule-deezer { fill = $deezer_45; }

// A paragraph with links in it: a wrapping row of word labels and link buttons.
class rich {
    wrap = true;
    align-items = "center";
    min-width = 0px;
}

class rich-strong {
    font = "Golos-600";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
}

class rich-base {
    font-size = 16px;
    line-height = 1.625;
}

class run-base {
    font-size = 16px;
    line-height = 1.625;
}

class spinner {
    font = "Heroicons";
    font-color = $chalk;
}

// animate-pulse, without the pulse: a sheet can't fade a plane by a sine.
class skeleton {
    fill = $surface_200;
    border-radius = 4px;
}

// <select>
class select {
    direction = "horizontal";
    align-items = "center";
    justify = "between";
    gap = 8px;
    min-height = 44px;
    padding-left = 12px;
    padding-right = 12px;
}

class select-text {
    min-width = 0px;
    font = "Golos-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class select-chevron {
    shrink = 0;
    font = "Heroicons";
    font-size = 16px;
    line-height = 0;
    font-color = $fog;
}

component dropdown {
    fill = $surface_100;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    padding = 4px;
}

component dropdown-item {
    padding = 8px;
    border-radius = 4px;
    font-size = 14px;
    state[hovered] = { fill = $surface_200; };
}
