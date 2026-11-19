// app.css's @theme, as DSL variables. No colour-mix() in the DSL, so a translucent shade of a token
// is a token of its own, written out in hex.

var dark_0 = #06060d
var light_0 = #ffffff
var white = #ffffff
var gold = #e8b04b
var ember = #e85a4b
var deezer = #a238ff
var haze = #2a2638
var fog = #9b96ad
var chalk = #e9e6f2

var primary_0 = #8171fc
var primary_100 = #9280fd
var primary_200 = #a28ffe
var primary_300 = #b09ffe
var primary_400 = #beaeff
var primary_500 = #ccbeff
var primary_600 = #6b57f5

var surface_0 = #14121f
var surface_100 = #1b1828
var surface_200 = #28243a
var surface_300 = #3d394d
var surface_400 = #696576
var surface_500 = #9895a2

var dark_0_45 = #06060d73
var dark_0_60 = #06060d99
var dark_0_74 = #06060dbd
var dark_0_75 = #06060dbf
var dark_0_84 = #06060dd6
var surface_100_85 = #1b1828d9
var surface_100_94 = #1b1828f0
var surface_100_95 = #1b1828f2
var surface_0_50 = #14121f80
var surface_0_94 = #14121ff0
var gold_10 = #e8b04b1a
var gold_17 = #e8b04b2b
var gold_25 = #e8b04b40
var gold_30 = #e8b04b4d
var gold_35 = #e8b04b59
var gold_45 = #e8b04b73
var ember_45 = #e85a4b73
var ember_50 = #e85a4b80
var deezer_45 = #a238ff73
var primary_0_14 = #8171fc24
var primary_0_18 = #8171fc2e
var primary_0_40 = #8171fc66
var white_10 = #ffffff1a

// Every label's box is as tall as a browser's line: app.html's body is leading-relaxed, which text
// of an arbitrary size inherits. A class with a Tailwind size (text-xs, text-sm, …) sets that
// size's own leading instead; icons keep the font's.
component label {
    line-height = 1.625;
}
