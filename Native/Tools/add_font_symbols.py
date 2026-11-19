"""Copies the few symbols the UI shows that the bundled font subsets lack (≈ → ✕ ∓) into each of
them, from the full JetBrains Mono at the nearest weight. A browser falls back to another font for
such a character; Sundex has no fallback chain, so the glyphs are put where the label looks.

    python3 -I Tools/add_font_symbols.py [/path/to/JetBrainsMono/ttf/dir]

Idempotent: a font that already maps a symbol keeps its own glyph.
"""
import sys
from pathlib import Path

from fontTools.pens.recordingPen import DecomposingRecordingPen
from fontTools.pens.transformPen import TransformPen
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

SYMBOLS = "≈→✕∓"
SOURCE_WEIGHT = {"200": "ExtraLight", "300": "Light", "400": "Regular", "500": "Medium", "600": "SemiBold",
                 "700": "Bold"}

source_dir = Path(sys.argv[1] if len(sys.argv) > 1 else "/usr/share/fonts/TTF")
fonts = Path(__file__).resolve().parent.parent / "Assets" / "Fonts"

for path in sorted(fonts.glob("*.ttf")):
    if path.stem == "Heroicons":
        continue
    weight = path.stem.rsplit("-", 1)[1]
    source = TTFont(source_dir / f"JetBrainsMono-{SOURCE_WEIGHT[weight]}.ttf")
    font = TTFont(path)
    scale = font["head"].unitsPerEm / source["head"].unitsPerEm
    cmap, source_cmap = font.getBestCmap(), source.getBestCmap()
    added = []
    for char in SYMBOLS:
        code = ord(char)
        if code in cmap or code not in source_cmap:
            continue
        name = f"uni{code:04X}"
        recording = DecomposingRecordingPen(source.getGlyphSet())
        source.getGlyphSet()[source_cmap[code]].draw(recording)
        pen = TTGlyphPen(None)
        recording.replay(TransformPen(pen, (scale, 0, 0, scale, 0, 0)))
        # glyf shares the font's glyph order and appends the new name to it.
        font["glyf"][name] = pen.glyph()
        width, _ = source["hmtx"][source_cmap[code]]
        font["hmtx"][name] = (round(width * scale), 0)
        for table in font["cmap"].tables:
            if table.isUnicode():
                table.cmap[code] = name
        added.append(char)
    if added:
        font.save(path)
    print(path.name, "added", "".join(added) or "nothing")
