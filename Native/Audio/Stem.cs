using System.Diagnostics;
using Sundex.Audio;

namespace Musicrain.Audio;

/// <summary>
///     The studio's <c>&lt;audio&gt;</c>: one whole stem, decoded by ffmpeg into memory and played by
///     a voice of its own on the player's output. The stem is seekable because it is all here;
///     studio.py answers no Range requests, which is why the page downloaded a blob for the same reason.
/// </summary>
public static class Stem
{
    private const int Rate = 48000;

    private static AudioBuffer? _buffer;
    private static AudioVoice? _voice;

    public static double Position => (_voice?.Position ?? 0) / (double)Rate;

    public static double Volume
    {
        set => _voice?.Volume = (float)value;
    }

    public static async Task Load(byte[] file)
    {
        var samples = await Decode(file);
        Clear();
        var device = Player.Device ?? throw new InvalidOperationException("The player hasn't opened an output yet.");
        _buffer = device.CreateBuffer(samples, 2, Rate);
        _voice = _buffer.CreateVoice();
    }

    private static async Task<float[]> Decode(byte[] file)
    {
        var info = new ProcessStartInfo("ffmpeg") { RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-i", "pipe:0", "-f", "f32le", "-ar", Rate.ToString(), "-ac", "2", "pipe:1" })
            info.ArgumentList.Add(arg);
        using var process = Process.Start(info)!;

        var feed = Task.Run(async () =>
        {
            await process.StandardInput.BaseStream.WriteAsync(file);
            process.StandardInput.Close();
        });
        var errors = process.StandardError.ReadToEndAsync();
        using var pcm = new MemoryStream();
        await process.StandardOutput.BaseStream.CopyToAsync(pcm);
        await feed;
        await process.WaitForExitAsync();
        if (process.ExitCode != 0) throw new IOException($"ffmpeg could not read the stem: {await errors}");

        var bytes = pcm.GetBuffer();
        var samples = new float[pcm.Length / sizeof(float)];
        Buffer.BlockCopy(bytes, 0, samples, 0, samples.Length * sizeof(float));
        return samples;
    }

    // Past the end the voice stops; seeking it back while unpaused plays it on, as the player's clock can.
    public static void Seek(double seconds) => _voice?.Seek((long)(Math.Max(0, seconds) * Rate));

    public static void Play() => _voice?.Paused = false;

    public static void Pause() => _voice?.Paused = true;

    public static void Clear()
    {
        // the buffer takes its voice with it
        _buffer?.Dispose();
        _buffer = null;
        _voice = null;
    }
}
