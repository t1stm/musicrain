using Sundex.Reactive;
using Musicrain.Core;

namespace Musicrain.Logic;

/// <summary>lib/syncClock.ts, constant for constant. Its reasoning lives in the original's comments.</summary>
public sealed class SyncClock
{
    public const int SyncWindow = 16;
    public const double LinkWindowSeconds = 90;
    public const double ProportionalGain = 0.15;
    public const double SyncDeadbandSeconds = 0.035;
    public const double SyncTargetSeconds = 0.01;
    public const double MaxDeadbandSeconds = 0.25;
    public const int MinSteeringSamples = 4;
    public const double MaxRateDeviation = 0.02;
    public const double HardSeekSeconds = 0.75;
    public const double FirstReadingSnapSeconds = 0.05;
    public const double MinSyncSpacingMs = 250;
    public const double SettledSyncSpacingMs = 2000;
    public const int DriftWindow = 240;
    public const int DriftMinimumSamples = 60;
    public const double DriftMinimumSpanSeconds = 300;

    public static bool Debug = true;

    private readonly List<(double Err, double Rtt, double Spent)> _samples = [];
    private readonly List<(double At, double Rtt, double? Skew)> _links = [];
    private readonly List<(double At, double Open)> _history = [];
    private double _corrected;
    private double? _lastSampleAt;

    public double Rate = 1;
    public bool Settled;
    public bool Steering;

    private static void Log(string action, string detail)
    {
        if (Debug) App.Log.Debug("[syncClock] {Action}: {Detail}", action, detail);
    }

    private static string Milliseconds(double seconds) => $"{seconds * 1000:F1}ms";

    public double Sample(double sentAt, double receivedAt, double reported, double position, double serverUtcMs = double.NaN)
    {
        if (!double.IsFinite(reported))
        {
            Log("sample dropped", $"server reported {reported}");
            return Error;
        }

        var rtt = Math.Max(0, receivedAt - sentAt) / 1000;
        var at = receivedAt / 1000;

        if (_lastSampleAt != null) _corrected += (Rate - 1) * (at - _lastSampleAt.Value);
        _lastSampleAt = at;

        var err = reported + rtt / 2 - position;
        _samples.Add((err, rtt, _corrected));
        if (_samples.Count > SyncWindow) _samples.RemoveAt(0);

        double? skew = double.IsFinite(serverUtcMs) ? serverUtcMs - (sentAt + receivedAt) / 2 : null;
        _links.Add((at, rtt, skew));
        _links.RemoveAll(link => at - link.At > LinkWindowSeconds);

        _history.Add((at, err + _corrected));
        if (_history.Count > DriftWindow) _history.RemoveAt(0);

        Log("sample", $"raw={Milliseconds(err)} filtered={Milliseconds(Error)} rtt={Milliseconds(rtt)} skew={(skew == null ? "unstamped" : $"{skew:F0}ms")} spent={Milliseconds(_corrected)} samples={_samples.Count}");
        return Error;
    }

    public double Error
    {
        get
        {
            if (_samples.Count == 0) return 0;
            var best = _samples[0];
            foreach (var sample in _samples)
                if (sample.Rtt < best.Rtt)
                    best = sample;
            return best.Err - (_corrected - best.Spent);
        }
    }

    public double HalfRtt => _links.Count == 0 ? 0 : _links.Min(link => link.Rtt) / 2;

    public double? Skew
    {
        get
        {
            (double At, double Rtt, double? Skew)? best = null;
            foreach (var link in _links)
                if (link.Skew != null && (best == null || link.Rtt < best.Value.Rtt))
                    best = link;
            return best?.Skew;
        }
    }

    public double StalenessOf(double serverUtcMs, double at)
    {
        var skew = Skew;
        if (skew == null || !double.IsFinite(serverUtcMs))
        {
            Log("staleness", $"unstamped frame, assuming halfRtt={Milliseconds(HalfRtt)}");
            return HalfRtt;
        }

        var staleness = Math.Max(0, (at + skew.Value - serverUtcMs) / 1000);
        Log("staleness", $"frame spent {Milliseconds(staleness)} in flight, skew={skew:F0}ms");
        return staleness;
    }

    public double? Drift
    {
        get
        {
            if (_history.Count < DriftMinimumSamples) return null;
            var span = _history[^1].At - _history[0].At;
            if (span < DriftMinimumSpanSeconds) return null;
            return -Slope();
        }
    }

    private double Slope()
    {
        var count = _history.Count;
        var meanAt = _history.Sum(point => point.At) / count;
        var meanOpen = _history.Sum(point => point.Open) / count;
        double covariance = 0, variance = 0;
        foreach (var point in _history)
        {
            covariance += (point.At - meanAt) * (point.Open - meanOpen);
            variance += (point.At - meanAt) * (point.At - meanAt);
        }

        return variance == 0 ? 0 : covariance / variance;
    }

    public double Deadband
    {
        get
        {
            if (_links.Count < 4) return SyncDeadbandSeconds;
            var trips = _links.Select(link => link.Rtt).OrderBy(trip => trip).ToList();
            return Math.Clamp(trips[trips.Count >> 1] - trips[0], SyncDeadbandSeconds, MaxDeadbandSeconds);
        }
    }

    public bool ShouldSeek(double error)
    {
        var threshold = Settled ? HardSeekSeconds : FirstReadingSnapSeconds;
        var seek = Math.Abs(error) > threshold;
        if (seek) Log("seek", $"err={Milliseconds(error)} past {(Settled ? "hard" : "first reading")} threshold={Milliseconds(threshold)}");
        return seek;
    }

    public double RateFor(double error)
    {
        var previous = Rate;
        var unfiltered = _samples.Count < MinSteeringSamples;
        Settled = true;
        if (unfiltered) Steering = false;
        else if (Math.Abs(error) > Deadband) Steering = true;
        else if (Math.Abs(error) <= SyncTargetSeconds) Steering = false;

        Rate = Steering ? Math.Clamp(1 + ProportionalGain * error, 1 - MaxRateDeviation, 1 + MaxRateDeviation) : 1;
        if (Rate != previous)
            Log("rate", $"{previous:F4} -> {Rate:F4} err={Milliseconds(error)} {(Steering ? "steering to" : "released at")} {Milliseconds(SyncTargetSeconds)}, engages past {Milliseconds(Deadband)}");
        return Rate;
    }

    public void Reset()
    {
        Log("reset", $"track change or join, dropping {_samples.Count} samples");
        _samples.Clear();
        Rate = 1;
        Steering = false;
        _lastSampleAt = null;
        Settled = false;
    }

    public void Seeked()
    {
        Log("seeked", $"jumped, dropping {_samples.Count} samples and steering from here");
        _samples.Clear();
        Rate = 1;
        Steering = false;
        Settled = true;
    }
}
