namespace Transcriber.Core.Audio;

/// <summary>What <see cref="NoSignalWatch.Add"/> found in a chunk.</summary>
public enum SignalChange
{
    /// <summary>Nothing new: still sounding, or still silent and already reported.</summary>
    None,

    /// <summary>The input has delivered nothing for <see cref="NoSignalWatch.Limit"/>. Reported once per stretch.</summary>
    Lost,

    /// <summary>Sound came back after <see cref="Lost"/> was reported.</summary>
    Restored,
}

/// <summary>
/// Notices, while recording, when an input has gone dead: every sample at (or within a couple of steps of)
/// zero for a sustained stretch. That's what a USB or Bluetooth input delivers when it opened but never
/// started passing audio. A real microphone, even in a silent room, always has some noise, so a quiet
/// room doesn't trigger it. That's why this checks the peak against a tiny threshold rather than using
/// <see cref="AudioConvert.IsSilent"/>'s -60 dBFS RMS, which a quiet room with a low-gain mic can fall under.
/// Fed per-chunk stats from the capture loop; allocates nothing per chunk. Not thread-safe: call from one thread.
/// </summary>
public sealed class NoSignalWatch
{
    /// <summary>Peaks at or below this (in 16-bit steps) count as no signal: dither and rounding, not a microphone.</summary>
    public const int DefaultThreshold = 2;

    private readonly long _limitFrames;
    private readonly int _threshold;
    private long _silentFrames;

    /// <param name="sampleRate">Frames per second of the input.</param>
    /// <param name="limit">How long the input must be dead before it's reported (at least one frame).</param>
    /// <param name="threshold">Largest |sample| (16-bit scale) that still counts as no signal.</param>
    public NoSignalWatch(int sampleRate, TimeSpan limit, int threshold = DefaultThreshold)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);
        ArgumentOutOfRangeException.ThrowIfNegative(threshold);
        _limitFrames = Math.Max(1, (long)Math.Ceiling(limit.TotalSeconds * sampleRate));
        _threshold = threshold;
        Limit = limit;
    }

    public TimeSpan Limit { get; }

    /// <summary>True from <see cref="SignalChange.Lost"/> until <see cref="SignalChange.Restored"/>.</summary>
    public bool IsLost { get; private set; }

    /// <summary>
    /// Takes one chunk's loudest |sample| on the 16-bit scale (0…32768) and its length in frames. A chunk
    /// with any sound in it counts as sound, so the input must be dead for a full <see cref="Limit"/> of
    /// consecutive chunks before it's reported, whatever size the chunks are.
    /// </summary>
    public SignalChange Add(int peak, int frames)
    {
        if (frames <= 0) return SignalChange.None;

        if (peak > _threshold)
        {
            _silentFrames = 0;
            if (!IsLost) return SignalChange.None;
            IsLost = false;
            return SignalChange.Restored;
        }

        _silentFrames += frames;
        if (IsLost || _silentFrames < _limitFrames) return SignalChange.None;
        IsLost = true;
        return SignalChange.Lost;
    }

    /// <summary>Convenience for 16-bit PCM: finds the chunk's peak and calls <see cref="Add(int, int)"/>.</summary>
    public SignalChange Add(ReadOnlySpan<short> samples)
    {
        int peak = 0;
        foreach (var s in samples) peak = Math.Max(peak, Math.Abs((int)s));
        return Add(peak, samples.Length);
    }
}
