import "Assets/Styles/common.snx.ss";

class strip {
    shrink = 0;
    height = 38px;
    align-items = "center";
    justify = "between";
    gap = 8px;
    padding-left = 12px;
    padding-right = 12px;
    fill = $surface_100;
    overflow = "hidden";
    media[min-width = 640px] = { height = 46px; gap = 16px; padding-left = 16px; padding-right = 16px; };
}

class strip-left {
    min-width = 0px;
    align-items = "center";
    gap = 12px;
}

class strip-right {
    shrink = 0;
    align-items = "center";
    gap = 12px;
}

class strip-field {
    width = 224px;
    height = 30px;
}

class strip-title {
    min-width = 0px;
    font = "Unbounded-400";
    font-size = 14px;
    line-height = 1.4286;
    font-color = $chalk;
    truncate = true;
}

class strip-description {
    visible = false;
    min-width = 0px;
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    truncate = true;
    media[min-width = 640px] = { visible = true; };
}

class strip-icon-button {
    padding = 4px;
    border-radius = 4px;
}

class strip-icon {
    font = "Heroicons";
    font-size = 14px;
    line-height = 0;
    font-color = $fog;
}

class strip-state {
    font = "JetBrainsMono-400";
    font-size = 11.5px;
    letter-spacing = 0.09;
    font-color = $fog;
}

class holding {
    font-color = $gold;
    fill = $gold_30;
}

class playing {
    font-color = $primary_500;
    fill = $primary_0;
}

class strip-md {
    visible = false;
    media[min-width = 768px] = { visible = true; };
}

class strip-stat {
    font = "JetBrainsMono-400";
    font-size = 10.88px;
    font-color = $fog;
}

class strip-leave {
    group = true;
    min-height = 32px;
    padding-left = 8px;
    padding-right = 8px;
    padding-top = 4px;
    padding-bottom = 4px;
    border-radius = 6px;
    border-width = 1px;
    border-color = $haze;
    state[hovered] = { fill = $surface_200; };
}

class strip-leave-text {
    font = "Golos-600";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $fog;
    state[group-hovered] = { font-color = $chalk; };
}

class strip-rail {
    position = "absolute";
    left = 0px;
    right = 0px;
    bottom = 0px;
    height = 1px;
    fill = $haze;
}

class tooltip-text {
    font = "Golos-400";
    font-size = 12px;
    line-height = 1.3333;
    font-color = $chalk;
}
