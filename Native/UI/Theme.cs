using OpenTK.Mathematics;
using Sundex.Style.DSL.Abstract.Values;

namespace Musicrain.UI;

/// <summary>
///     The tokens code needs directly. The stylesheet has its own copy in theme.snx.ss; values in a
///     sheet can't be read back by name without going through StyleSheet's internals per lookup.
/// </summary>
public static class Theme
{
    public static readonly Vector4 Dark0 = Hex("#06060d");
    public static readonly Vector4 Gold = Hex("#e8b04b");
    public static readonly Vector4 Ember = Hex("#e85a4b");
    public static readonly Vector4 Deezer = Hex("#a238ff");
    public static readonly Vector4 Haze = Hex("#2a2638");
    public static readonly Vector4 Fog = Hex("#9b96ad");
    public static readonly Vector4 Chalk = Hex("#e9e6f2");
    public static readonly Vector4 Primary0 = Hex("#8171fc");
    public static readonly Vector4 Primary200 = Hex("#a28ffe");
    public static readonly Vector4 Primary400 = Hex("#beaeff");
    public static readonly Vector4 Primary500 = Hex("#ccbeff");
    public static readonly Vector4 Primary600 = Hex("#6b57f5");
    public static readonly Vector4 Surface0 = Hex("#14121f");
    public static readonly Vector4 Surface100 = Hex("#1b1828");
    public static readonly Vector4 Surface200 = Hex("#28243a");
    public static readonly Vector4 Surface300 = Hex("#3d394d");
    public static readonly Vector4 Surface400 = Hex("#696576");

    public static Vector4 Hex(string hex) => new ColorValue(hex).Vector;

    /// <summary>An HTTP status's colour, as <c>Lib.StatusTone</c> names it.</summary>
    public static Vector4 Status(int status) =>
        status >= 500 ? Ember : status >= 400 ? Gold : status is >= 200 and < 300 ? Primary500 : Fog;

    /// <summary>A source badge's fill, by <c>Lib.SourceOf</c>'s badge name.</summary>
    public static Vector4 Badge(string name) => name switch
    {
        "gold" => Gold,
        "deezer" => Deezer,
        "ember" => Ember,
        _ => Surface400
    };
}
