import "Assets/Styles/common.snx.ss";

// components/header/Header.svelte.
class header {
    height = 48px;
    shrink = 0;
    justify = "between";
    align-items = "center";
    gap = 8px;
    padding-left = 12px;
    padding-right = 12px;
    fill = $surface_0;
    media[min-width = 640px] = { height = 56px; padding-left = 16px; padding-right = 16px; };
}

class left {
    shrink = 0;
    align-items = "center";
    gap = 8px;
    media[min-width = 640px] = { margin-right = 8px; };
}

class brand {
    direction = "horizontal";
    align-items = "center";
    gap = 6px;
    padding = 0px;
    border-radius = 6px;
}

class wordmark {
    visible = false;
    align-items = "center";
    media[min-width = 640px] = { visible = true; };
}

class word-music {
    font = "Unbounded-200";
    font-size = 18px;
    line-height = 1.5556;
    letter-spacing = -0.025;
    font-color = $chalk;
}

class word-rain {
    font = "Unbounded-500";
    font-size = 18px;
    line-height = 1.5556;
    letter-spacing = -0.025;
    font-color = $primary_500;
}

class cloud {
    font-size = 24px;
    line-height = 0;
    font-color = $primary_500;
}

class beaker {
    visible = false;
    font-size = 14px;
    line-height = 0;
    font-color = $fog;
    align-self = "end";
    margin-bottom = 4px;
    media[min-width = 640px] = { visible = true; };
}

// A way into a section: its colour on hover, and while you are in it.
class door {
    group = true;
    width = 36px;
    height = 36px;
    shrink = 0;
    padding = 0px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    media[min-width = 640px] = { width = 40px; height = 40px; };
}

class door-icon {
    font-size = 20px;
    line-height = 0;
    font-color = $fog;
}

class door-gold {
    state[hovered] = { border-color = $gold; };
}

class door-primary {
    state[hovered] = { border-color = $primary_0; };
}

class active {
    border-color = $primary_0;
}

class active-gold {
    border-color = $gold;
}

// The door's icon takes its section's colour on hover, and while you are in it.
class door-icon-gold {
    state[group-hovered] = { font-color = $gold; };
}

class door-icon-primary {
    state[group-hovered] = { font-color = $primary_500; };
}

class lit-gold {
    font-color = $gold;
}

class lit-primary {
    font-color = $primary_500;
}

class search {
    grow = 1;
    min-width = 0px;
    gap = 8px;
    max-width = 512px;
}

// Stretched to the 40px button beside it.
class search-field {
    grow = 1;
    min-width = 0px;
    height = 40px;
}

class search-button {
    visible = false;
    width = 40px;
    height = 40px;
    padding = 0px;
    border-radius = 6px;
    fill = $primary_600;
    state[hovered] = { fill = $primary_0; };
    media[min-width = 640px] = { visible = true; };
}

class search-icon {
    font-size = 24px;
    line-height = 0;
    font-color = $white;
}

class right {
    shrink = 0;
    align-items = "center";
    gap = 8px;
}

class avatar {
    width = 36px;
    height = 36px;
    padding = 0px;
    border-radius = 18px;
    fill = $primary_600;
    media[min-width = 640px] = { width = 40px; height = 40px; border-radius = 20px; };
}

class avatar-icon {
    font-size = 24px;
    line-height = 0;
    font-color = $white;
}
