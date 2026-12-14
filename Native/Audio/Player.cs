using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Musicrain.Core;
using Musicrain.Logic;
using Musicrain.Stores;
using Sundex.Audio;
using Sundex.Reactive;
using static Sundex.Reactive.Rx;

namespace Musicrain.Audio;

/// <summary>
///     The two engines of Player.svelte, on one pipeline: ffmpeg decodes to PCM on a pipe and a Sundex
///     push stream plays it. Alone, the next track's samples follow the current one's on the same
///     stream, which is the gapless join Web Audio needed a scheduler for. In a room there is
///     no next track and the stream's sample rate is what the room's clock steers.
/// </summary>
public static partial class Player
{
    private const int SampleRate = 48000;
    private const int BytesPerFrame = 8;
    private const double LeadSeconds = 2;

    /// <summary>
    ///     What a track needs decoded ahead to count as loaded, and so what the buffer gauge fills
    ///     toward: the web's 3 s runway can't apply, since the feed never runs further ahead than
    ///     <see cref="LeadSeconds" /> and the gauge would read as buffering for good.
    /// </summary>
    public const double RunwaySeconds = 1.5;

    private static AudioStream? _stream;
    private static readonly object Gate = new();

    private static Segment? _current;
    private static Segment? _next;
    private static long _framesPut;
    private static long _base;

    private static string _wanted = "";
    private static double _reported = double.NaN;
    private static string _queued = "";
    private static bool _started;

    /// <summary>One track on the stream: where its samples start, and the decoder filling it.</summary>
    private sealed class Segment
    {
        public required string Id;
        public required string Url;
        public double SeekOffset;
        public long StartFrame;
        public long FramesPut;
        public Decoder? Decoder;
        public bool Eof;
        public int Attempts;
        public bool Loaded;
        public bool Failed;

        /// <summary>
        ///     Whether ffmpeg may seek in the file. It can't while the server is still encoding it (no
        ///     byte ranges until the encode is done), and then it decodes its way there instead.
        /// </summary>
        public bool CanJump = true;
    }

    private sealed class Decoder
    {
        private readonly Process _process;
        private readonly Queue<byte[]> _chunks = new();
        private readonly CancellationTokenSource _cancel = new();
        private readonly List<string> _errors = [];
        private const int MaxChunks = 64;

        /// <summary>Frames in one chunk off the pipe.</summary>
        public const int ChunkFrames = 64 * 1024 / BytesPerFrame;

        public Decoder(string url, double seek, bool jump)
        {
            var info = new ProcessStartInfo("ffmpeg")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false
            };
            foreach (var arg in new[] { "-hide_banner", "-loglevel", "error", "-nostdin" }) info.ArgumentList.Add(arg);
            var at = seek.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
            if (seek > 0 && jump)
            {
                info.ArgumentList.Add("-ss");
                info.ArgumentList.Add(at);
            }

            info.ArgumentList.Add("-i");
            info.ArgumentList.Add(url);
            if (seek > 0 && !jump)
            {
                info.ArgumentList.Add("-ss");
                info.ArgumentList.Add(at);
            }

            foreach (var arg in new[] { "-vn", "-f", "f32le", "-ac", "2", "-ar", SampleRate.ToString(), "pipe:1" })
                info.ArgumentList.Add(arg);

            _process = Process.Start(info) ?? throw new InvalidOperationException("ffmpeg did not start");
            _ = Task.Run(Pump);
            _ = Task.Run(ReadErrors);
        }

        public bool Done { get; private set; }
        public int ExitCode { get; private set; }

        public string Reason
        {
            get
            {
                lock (_errors)
                {
                    foreach (var line in _errors)
                    {
                        var match = HttpStatus().Match(line);
                        if (match.Success) return match.Groups[1].Value;
                    }

                    return _errors.Any(line => line.Contains("Invalid data")) ? "decode" : "network";
                }
            }
        }

        private async Task Pump()
        {
            var output = _process.StandardOutput.BaseStream;
            try
            {
                while (!_cancel.IsCancellationRequested)
                {
                    lock (_chunks)
                    {
                        if (_chunks.Count >= MaxChunks)
                        {
                            Monitor.Wait(_chunks, 50);
                            continue;
                        }
                    }

                    var buffer = new byte[ChunkFrames * BytesPerFrame];
                    var filled = 0;
                    while (filled < buffer.Length)
                    {
                        var read = await output.ReadAsync(buffer.AsMemory(filled), _cancel.Token);
                        if (read == 0) break;
                        filled += read;
                    }

                    if (filled == 0) break;
                    var whole = filled - filled % BytesPerFrame;
                    var last = filled < buffer.Length;
                    if (whole != buffer.Length) Array.Resize(ref buffer, whole);
                    lock (_chunks) _chunks.Enqueue(buffer);
                    if (last) break;
                }
            }
            catch (Exception exception) when (exception is OperationCanceledException or IOException or ObjectDisposedException)
            {
            }

            try
            {
                if (!_cancel.IsCancellationRequested) await _process.WaitForExitAsync(_cancel.Token);
                ExitCode = _process.HasExited ? _process.ExitCode : 0;
            }
            catch (Exception exception) when (exception is OperationCanceledException or InvalidOperationException)
            {
            }

            Done = true;
        }

        private async Task ReadErrors()
        {
            try
            {
                while (await _process.StandardError.ReadLineAsync(_cancel.Token) is { } line)
                    lock (_errors)
                        _errors.Add(line);
            }
            catch (Exception exception) when (exception is OperationCanceledException or IOException or ObjectDisposedException)
            {
            }
        }

        public byte[]? Take()
        {
            lock (_chunks)
            {
                if (!_chunks.TryDequeue(out var chunk)) return null;
                Monitor.PulseAll(_chunks);
                return chunk;
            }
        }

        public bool Empty
        {
            get
            {
                lock (_chunks) return _chunks.Count == 0;
            }
        }

        public void Kill()
        {
            _cancel.Cancel();
            lock (_chunks) Monitor.PulseAll(_chunks);
            try
            {
                if (!_process.HasExited) _process.Kill();
            }
            catch (Exception exception) when (exception is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
            }
        }
    }

    [GeneratedRegex(@"(?:Server returned|HTTP error) (\d{3})")]
    private static partial Regex HttpStatus();

    /// <summary>The output everything plays on, once <see cref="Start" /> has opened it.</summary>
    internal static AudioDevice? Device { get; private set; }

    public static void Start()
    {
        if (_started) return;
        _started = true;

        // Part of the output's name, any case, as the system lists it; the default output without one.
        // "none" plays nothing and keeps time, and so does "0", which was BASS's no-sound device.
        var name = Environment.GetEnvironmentVariable("MUSICRAIN_AUDIO_DEVICE");
        var silent = name is "none" or "0";
        var device = Device = AudioDevice.Open(App.Log, silent ? null : name, silent);
        AudioState.Blocked.Value = device.Silent && !silent;
        AudioState.MeasuredMs.Value = (int)Math.Round(device.LatencySeconds * 1000);

        // LeadSeconds of queue, and room for the chunk that tops it up.
        _stream = device.CreateStream(SampleRate, 2, (int)(SampleRate * LeadSeconds) + 2 * Decoder.ChunkFrames);
        _stream.Refill = Refill;
        App.Log.Information("[Audio] Stream on {Device}, latency {Latency} ms", device.Name, AudioState.MeasuredMs.Peek);

        AudioState.PositionNow = Position;
        InstallEffects();
    }

    public static void Shutdown()
    {
        lock (Gate)
        {
            _current?.Decoder?.Kill();
            _next?.Decoder?.Kill();
        }

        Device?.Dispose();
    }

    private static double LatencySeconds => (AudioState.MeasuredMs.Peek + AudioState.LatencyMsSignal.Peek) / 1000d;

    private static long Played()
    {
        return _stream == null ? 0 : _base + _stream.PlayedPosition;
    }

    private static double Position()
    {
        lock (Gate)
        {
            var current = _current;
            if (current == null) return AudioState.CurrentSeconds.Peek;
            var seconds = current.SeekOffset + Math.Max(0, Played() - current.StartFrame) / (double)SampleRate;
            return Math.Max(seconds - LatencySeconds, 0);
        }
    }

    private static void InstallEffects()
    {
        // The Gapless and Audio components' effects, in the order they were written.
        Effect(() =>
        {
            var id = Current.Id.Value;
            if (id == _wanted) return;
            _wanted = id;
            Untrack(() =>
            {
                if (id == "") Stop();
                else Begin(id, AudioState.CurrentSeconds.Peek);
            });
        });

        Effect(() =>
        {
            var paused = AudioState.Paused.Value;
            Untrack(() =>
            {
                if (_stream == null) return;
                if (paused)
                {
                    _stream.Paused = true;
                    // Report skips while paused: without this the shown position stops up to a
                    // report early, behind where a restamp at the playhead lands.
                    AudioState.CurrentSeconds.Value = _reported = Position();
                    return;
                }

                // A track that gave up has nothing to resume: playing it is asking for it again.
                lock (Gate)
                {
                    if (_current == null && Current.Id.Peek != "") Begin(Current.Id.Peek, AudioState.CurrentSeconds.Peek);
                }

                _stream.Paused = false;
            });
        });

        Effect(() =>
        {
            var seconds = AudioState.CurrentSeconds.Value;
            Untrack(() =>
            {
                // Its own report, read back: a slow frame between the two is not a seek.
                var own = seconds.Equals(_reported);
                // Seen: Report may write again (see there).
                _reported = seconds;
                lock (Gate)
                {
                    if (_current == null) return;
                }

                // A track about to change starts where it's told to, without a restart first.
                if (own || Current.Id.Peek != _wanted) return;
                if (Math.Abs(Position() - seconds) <= 0.25) return;
                App.Log.Debug("[Audio] Seek to {Seconds:F2}", seconds);
                Begin(Current.Id.Peek, seconds);
            });
        });

        Effect(() =>
        {
            var inRoom = RoomSession.InRoom;
            var index = Queue.CurrentIndex.Value;
            var items = Queue.Items.Value;
            var next = !inRoom && index + 1 < items.Count ? items[index + 1].Id : "";
            var quality = Quality.Codec.Value + Quality.Bitrate.Value;
            Untrack(() => QueueNext(next, quality));
        });

        Effect(() =>
        {
            var volume = AudioState.Volume.Value;
            _stream?.Volume = (float)volume;
        });

        // The room's clock steers the rate. The stream resamples for it, which is what preservesPitch off did.
        Effect(() =>
        {
            var rate = AudioState.Rate.Value;
            if (rate > 0) _stream?.Rate = (float)rate;
        });

        // Audio.svelte's head start: a room's next encode starts 20 s before it is needed.
        Effect(() =>
        {
            var length = Current.LengthSeconds.Value;
            if (length < 1 || !RoomSession.InRoom) return;
            if (length - AudioState.CurrentSeconds.Value < 20) Untrack(Queue.PreloadNext);
        });

        Frame.Every(100, Report);
        Frame.Every(25, Advance);
    }

    private static void Report()
    {
        if (AudioState.Paused.Peek) return;
        // Someone else's write (the seek bar, the room) that the seek effect hasn't seen yet: it
        // runs at the frame's flush, after the timers, so writing over it here lost about one
        // seek in five.
        if (!AudioState.CurrentSeconds.Peek.Equals(_reported)) return;
        lock (Gate)
        {
            if (_current == null) return;
        }

        AudioState.CurrentSeconds.Value = _reported = Position();
    }

    private static void Stop()
    {
        lock (Gate)
        {
            _current?.Decoder?.Kill();
            _next?.Decoder?.Kill();
            _current = null;
            _next = null;
            _queued = "";
            Flush();
        }

        AudioState.BufferedSeconds.Value = 0;
    }

    private static void Flush()
    {
        if (_stream == null) return;
        _stream.Flush(0);
        _base = 0;
        _framesPut = 0;
    }

    private static Segment NewSegment(string id, double seek)
    {
        var segment = new Segment { Id = id, Url = Songs.DownloadUrl(id), SeekOffset = seek };
        OpenDecoder(segment);
        return segment;
    }

    private static void OpenDecoder(Segment segment)
    {
        try
        {
            segment.Decoder = new Decoder(segment.Url, segment.SeekOffset + segment.FramesPut / (double)SampleRate, segment.CanJump);
        }
        catch (Exception exception)
        {
            App.Log.Error("[Audio] ffmpeg: {Message}", exception.Message);
            segment.Failed = true;
        }
    }

    /// <summary>A track nobody spliced into: the first play, a skip, a jump, a seek.</summary>
    private static void Begin(string id, double at)
    {
        lock (Gate)
        {
            _current?.Decoder?.Kill();
            _next?.Decoder?.Kill();
            _next = null;
            _queued = "";
            Flush();
            _current = NewSegment(id, Math.Max(at, 0));
            AudioState.BufferedSeconds.Value = at;
            if (!AudioState.Paused.Peek) _stream?.Paused = false;
        }

        // Begin dropped the join, and the effect that sets it only re-runs when the queue moves.
        var index = Queue.CurrentIndex.Peek;
        var items = Queue.Items.Peek;
        var next = RoomSession.RoomId.Peek == null && index + 1 < items.Count ? items[index + 1].Id : "";
        QueueNext(next, Quality.Codec.Peek + Quality.Bitrate.Peek);
    }

    private static void QueueNext(string next, string quality)
    {
        var key = next == "" ? "" : quality + next;
        lock (Gate)
        {
            if (key == _queued) return;
            _queued = key;

            if (_next != null)
            {
                _next.Decoder?.Kill();
                var alreadyOnStream = _next.FramesPut > 0;
                _next = null;
                // Its first seconds are already behind the current track on the stream, and a
                // push stream can't take back part of its queue: restart from where we are.
                if (alreadyOnStream && _current != null)
                {
                    var position = Position();
                    var id = _current.Id;
                    Frame.Post(() => Begin(id, position));
                    return;
                }
            }

            if (next == "" || _current == null) return;
            _next = new Segment { Id = next, Url = Songs.DownloadUrl(next) };
        }
    }

    /// <summary>The stream's refill, on the audio device's feeder: puts chunks until the lead is full or the decoders run dry.</summary>
    private static void Refill()
    {
        while (true)
        {
            lock (Gate)
            {
                if (_stream == null || _current == null || Queued() >= SampleRate * LeadSeconds || !FeedOnce()) return;
            }
        }
    }

    private static long Queued() => _framesPut + _base - Played();

    /// <summary>Puts one chunk on the stream. True when it did.</summary>
    private static bool FeedOnce()
    {
        var segment = _current!;
        if (_next is { FramesPut: > 0 } || segment.Eof)
        {
            // The current track has run out of decoder: what follows is the next one's samples.
            if (_next == null) return false;
            segment = _next;
            if (segment.Decoder == null && !segment.Failed)
            {
                segment.StartFrame = _framesPut + _base;
                OpenDecoder(segment);
            }
        }

        var decoder = segment.Decoder;
        if (decoder == null || segment.Eof) return false;

        var chunk = decoder.Take();
        if (chunk == null)
        {
            if (!decoder.Done || !decoder.Empty) return false;
            FinishDecoder(segment, decoder);
            return false;
        }

        _stream!.Put(MemoryMarshal.Cast<byte, float>(chunk));

        var frames = chunk.Length / BytesPerFrame;
        _framesPut += frames;
        segment.FramesPut += frames;

        // Under LeadSeconds, which is as far ahead as the feed goes: in a room's barrier nothing
        // plays until this says loaded, so anything over it would wait forever.
        if (!segment.Loaded && (segment.FramesPut >= SampleRate * RunwaySeconds || decoder.Done))
        {
            segment.Loaded = true;
            if (ReferenceEquals(segment, _current)) Frame.Post(OnLoaded);
        }

        if (ReferenceEquals(segment, _current))
        {
            var buffered = segment.SeekOffset + segment.FramesPut / (double)SampleRate;
            Frame.Post(() => AudioState.BufferedSeconds.Value = buffered);
        }

        return true;
    }

    private static void FinishDecoder(Segment segment, Decoder decoder)
    {
        if (decoder.ExitCode == 0 && segment.FramesPut > 0)
        {
            segment.Eof = true;
            if (ReferenceEquals(segment, _current))
            {
                if (!segment.Loaded)
                {
                    segment.Loaded = true;
                    Frame.Post(OnLoaded);
                }

                Frame.Post(() => AudioState.BufferedSeconds.Value = Current.LengthSeconds.Peek);
            }

            return;
        }

        if (segment.CanJump && segment.FramesPut == 0 && segment.SeekOffset > 0)
        {
            segment.CanJump = false;
            OpenDecoder(segment);
            return;
        }

        // A dropped connection or a busy encoder: back off and take it up from where it stopped.
        if (segment.Attempts++ < 3)
        {
            segment.Decoder = null;
            var wait = 250 * Math.Pow(2, segment.Attempts - 1);
            App.Log.Warning("[Audio] Decoder for {Id} ended ({Reason}), retry {Attempt}", segment.Id, decoder.Reason, segment.Attempts);
            Frame.Post(() => Unowned(() => Frame.After(wait, () =>
            {
                lock (Gate)
                {
                    if (ReferenceEquals(segment, _current) || ReferenceEquals(segment, _next)) OpenDecoder(segment);
                }
            })));
            return;
        }

        segment.Eof = true;
        segment.Failed = true;
        var reason = decoder.Reason;
        App.Log.Warning("[Audio] Gave up on {Id}: {Reason}", segment.Id, reason);
        if (ReferenceEquals(segment, _current)) Frame.Post(() => OnFailed(segment, reason));
    }

    private static void OnLoaded()
    {
        RoomSession.ReportLoaded();
        Skipped.Loaded();
        App.Log.Debug("[Audio] Loaded {Id}", Current.Id.Peek);
    }

    private static void OnFailed(Segment segment, string reason)
    {
        lock (Gate)
        {
            if (!ReferenceEquals(segment, _current)) return;
            if (segment.FramesPut > 0) return; // what did decode is still playing; End will come
            _current = null;
            _wanted = "";
        }

        ListenHistory.End("error");
        if (RoomSession.RoomId.Peek != null)
        {
            RoomSession.GiveUp(reason);
            _wanted = Current.Id.Peek;
            return;
        }

        var index = Queue.CurrentIndex.Peek;
        if (index < Queue.Items.Peek.Count && Skipped.Add(Queue.Items.Peek[index], reason)) Queue.NextTrack("autoplay");
        else AudioState.Paused.Value = true;
    }

    /// <summary>Watches the play position cross into the next track, or off the end of the last one.</summary>
    private static void Advance()
    {
        string? spliced = null;
        var ended = false;
        lock (Gate)
        {
            var current = _current;
            if (current == null) return;
            var played = Played();

            if (_next is { FramesPut: > 0 } next && played >= next.StartFrame)
            {
                current.Decoder?.Kill();
                _current = next;
                _next = null;
                _queued = "";
                spliced = next.Id;
            }
            else if (current.Eof && !current.Failed && _next is not { FramesPut: > 0 } &&
                     played >= current.StartFrame + current.FramesPut - 1 &&
                     _stream is { Paused: false })
            {
                ended = true;
                _current = null;
            }
        }

        if (spliced != null)
        {
            // The sound is already on the next track; the queue and the display catch up. Without
            // the claim on _wanted the track-change effect reads this as a jump and restarts it.
            _wanted = spliced;
            ListenHistory.End("finished");
            Queue.NextTrack("autoplay");
            AudioState.BufferedSeconds.Value = Current.LengthSeconds.Peek;
            Skipped.Loaded();
            AudioState.CurrentSeconds.Value = _reported = Position();
            App.Log.Information("[Audio] Spliced into {Id}", spliced);
        }
        else if (ended)
        {
            App.Log.Information("[Audio] Ended {Id}", Current.Id.Peek);
            ListenHistory.End("finished");
            if (RoomSession.RoomId.Peek != null)
            {
                RoomSession.ReportEnded();
            }
            else
            {
                _wanted = "";
                Queue.NextTrack("autoplay");
            }
        }
    }

    /// <summary>The state a test wants to see, in one line.</summary>
    public static string Describe()
    {
        lock (Gate)
        {
            var active = _stream == null ? "-" : _stream.Paused ? "Paused" : _stream.QueuedFrames == 0 ? "Stalled" : "Playing";
            return $"current={_current?.Id ?? "-"} put={_framesPut} played={Played()} active={active} next={_next?.Id ?? "-"} position={Position():F2}";
        }
    }
}
