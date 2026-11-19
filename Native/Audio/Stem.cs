using Sundex.Reactive;
using System.Diagnostics;
using System.Runtime.InteropServices;
using ManagedBass;

namespace Musicrain.Audio;

/// <summary>
///     The studio's <c>&lt;audio&gt;</c>: one whole stem, decoded by ffmpeg into memory and played by a
///     second BASS stream. The stem is seekable because it is all here; studio.py answers no
///     Range requests, which is why the page downloaded a blob for the same reason.
/// </summary>
public static class Stem
{
    private const int Rate = 48000;

    private static readonly StreamProcedure Procedure = Fill;
    private static float[] _samples = [];
    private static long _frame;
    private static int _stream;

    public static double Position => Volatile.Read(ref _frame) / (double)Rate;

    public static double Volume
    {
        set
        {
            if (_stream != 0) Bass.ChannelSetAttribute(_stream, ChannelAttribute.Volume, value);
        }
    }

    public static async Task Load(byte[] file)
    {
        var samples = await Decode(file);
        Clear();
        _samples = samples;
        Volatile.Write(ref _frame, 0);
        _stream = Bass.CreateStream(Rate, 2, BassFlags.Float, Procedure);
        // No playback buffer: what the procedure has handed over is what has been heard, near enough,
        // so the position can be held against the player's clock.
        Bass.ChannelSetAttribute(_stream, ChannelAttribute.Buffer, 0);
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

    private static int Fill(int handle, IntPtr buffer, int length, IntPtr user)
    {
        var frame = Volatile.Read(ref _frame);
        var samples = _samples;
        var start = frame * 2;
        var wanted = length / sizeof(float);
        var count = (int)Math.Clamp(samples.Length - start, 0, wanted);
        if (count > 0) Marshal.Copy(samples, (int)start, buffer, count);
        // Past the end it stays silent rather than ending: the player's clock can still seek back.
        if (count < wanted) Marshal.Copy(new float[wanted - count], 0, buffer + count * sizeof(float), wanted - count);
        Interlocked.CompareExchange(ref _frame, frame + wanted / 2, frame);
        return length;
    }

    public static void Seek(double seconds) => Volatile.Write(ref _frame, Math.Max(0, (long)(seconds * Rate)));

    public static void Play()
    {
        if (_stream != 0) Bass.ChannelPlay(_stream);
    }

    public static void Pause()
    {
        if (_stream != 0) Bass.ChannelPause(_stream);
    }

    public static void Clear()
    {
        if (_stream != 0) Bass.StreamFree(_stream);
        _stream = 0;
        _samples = [];
    }
}
