using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace Musicrain.UI;

/// <summary>A QR code as a PNG on disk, for an Image's src: an image can only be loaded, not handed pixels.</summary>
public static class Qr
{
    public static string File(string link)
    {
        var path = Path.Combine(Path.GetTempPath(), $"musicrain-qr-{(uint)link.GetHashCode():x8}.png");
        if (System.IO.File.Exists(path)) return path;
        var modules = QRCodeGenerator.GenerateQrCode(link, QRCodeGenerator.ECCLevel.M).ModuleMatrix;
        const int scale = 8;
        var size = modules.Count * scale;
        using var picture = new Image<Rgba32>(size, size);
        var dark = new Rgba32(0x06, 0x06, 0x0d);
        var light = new Rgba32(0xe9, 0xe6, 0xf2);
        for (var y = 0; y < size; y++)
        for (var x = 0; x < size; x++)
            picture[x, y] = modules[y / scale][x / scale] ? dark : light;
        picture.SaveAsPng(path);
        return path;
    }
}
