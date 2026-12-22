using Transcriber.Core.Audio;
using Xunit;

namespace Transcriber.Tests;

public class NoSignalWatchTests
{
    private const int Rate = 16000;
    private const int Chunk = Rate / 10; // what the Android recorder reads at a time
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(15);

    /// <summary>Feeds <paramref name="seconds"/> of audio in chunks and returns every change with the frame count it happened at.</summary>
    private static List<(SignalChange Change, long At)> Feed(NoSignalWatch watch, ref long position, double seconds,
        Func<long, short> sample, int chunk = Chunk)
    {
        var changes = new List<(SignalChange, long)>();
        var buffer = new short[chunk];
        long end = position + (long)(seconds * Rate);
        while (position < end)
        {
            int n = (int)Math.Min(chunk, end - position);
            for (int i = 0; i < n; i++) buffer[i] = sample(position + i);
            position += n;
            var change = watch.Add(buffer.AsSpan(0, n));
            if (change != SignalChange.None) changes.Add((change, position));
        }
        return changes;
    }

    private static short Zero(long _) => 0;

    private static Func<long, short> Noise(int amplitude, int seed = 1)
    {
        var random = new Random(seed);
        return _ => (short)random.Next(-amplitude, amplitude + 1);
    }

    private static short Tone(long i) => (short)(8000 * Math.Sin(2 * Math.PI * 440 * i / Rate));

    [Fact]
    public void All_zero_input_is_reported_at_15_seconds_and_not_before()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        Assert.Empty(Feed(watch, ref pos, 14.9, Zero));
        Assert.False(watch.IsLost);

        var changes = Feed(watch, ref pos, 0.1, Zero);
        Assert.Equal(new (SignalChange Change, long At)[] { (SignalChange.Lost, 15L * Rate) }, changes);
        Assert.True(watch.IsLost);
    }

    [Fact]
    public void Reports_once_per_silent_stretch()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        var changes = Feed(watch, ref pos, 120, Zero);

        Assert.Single(changes);
        Assert.Equal(SignalChange.Lost, changes[0].Change);
        Assert.True(watch.IsLost);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(5)]
    [InlineData(3)]
    public void A_quiet_rooms_noise_floor_is_never_reported(int amplitude)
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        Assert.Empty(Feed(watch, ref pos, 600, Noise(amplitude)));
        Assert.False(watch.IsLost);
    }

    [Fact]
    public void Tiny_rounding_noise_still_counts_as_no_signal()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        var changes = Feed(watch, ref pos, 16, Noise(NoSignalWatch.DefaultThreshold));

        Assert.Equal(SignalChange.Lost, Assert.Single(changes).Change);
    }

    [Fact]
    public void Sound_coming_back_clears_it()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;
        Feed(watch, ref pos, 20, Zero);
        Assert.True(watch.IsLost);

        var changes = Feed(watch, ref pos, 5, Noise(20));

        Assert.Equal(new (SignalChange Change, long At)[] { (SignalChange.Restored, 20L * Rate + Chunk) }, changes);
        Assert.False(watch.IsLost);
    }

    [Fact]
    public void A_second_silent_stretch_is_reported_again()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        var first = Feed(watch, ref pos, 30, Zero);
        var back = Feed(watch, ref pos, 10, Tone);
        var shortGap = Feed(watch, ref pos, 14, Zero);
        var again = Feed(watch, ref pos, 1, Tone);
        var second = Feed(watch, ref pos, 20, Zero);

        Assert.Equal(new (SignalChange Change, long At)[] { (SignalChange.Lost, 15L * Rate) }, first);
        Assert.Equal(new (SignalChange Change, long At)[] { (SignalChange.Restored, 30L * Rate + Chunk) }, back);
        Assert.Empty(shortGap); // under 15 s: nothing
        Assert.Empty(again);     // was never reported, so nothing to clear
        Assert.Equal(new (SignalChange Change, long At)[] { (SignalChange.Lost, 55L * Rate + 15L * Rate) }, second);
    }

    [Fact]
    public void A_single_sound_resets_the_count()
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        Feed(watch, ref pos, 10, Zero);
        Assert.Empty(Feed(watch, ref pos, 0.1, Tone));
        Assert.Empty(Feed(watch, ref pos, 14.8, Zero));
        Assert.Equal(SignalChange.Lost, Assert.Single(Feed(watch, ref pos, 0.2, Zero)).Change);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    [InlineData(160)]
    [InlineData(1600)]
    [InlineData(1601)]
    [InlineData(4096)]
    [InlineData(16000)]
    public void Fires_at_15_seconds_whatever_the_chunk_size(int chunk)
    {
        var watch = new NoSignalWatch(Rate, Limit);
        long pos = 0;

        var changes = Feed(watch, ref pos, 30, Zero, chunk);

        var (change, at) = Assert.Single(changes);
        Assert.Equal(SignalChange.Lost, change);
        // Reported by the chunk that completes 15 s, never earlier.
        Assert.InRange(at, 15L * Rate, 15L * Rate + chunk - 1);
    }

    [Fact]
    public void Stats_and_samples_overloads_agree()
    {
        var a = new NoSignalWatch(Rate, Limit);
        var b = new NoSignalWatch(Rate, Limit);
        var silent = new short[Chunk];
        var loud = new short[Chunk];
        loud[Chunk / 2] = -300;

        for (int i = 0; i < 200; i++)
            Assert.Equal(a.Add(silent), b.Add(0, Chunk));
        Assert.Equal(SignalChange.Restored, a.Add(loud));
        Assert.Equal(SignalChange.Restored, b.Add(300, Chunk));
    }

    [Fact]
    public void Empty_chunks_change_nothing()
    {
        var watch = new NoSignalWatch(Rate, Limit);

        Assert.Equal(SignalChange.None, watch.Add(0, 0));
        Assert.Equal(SignalChange.None, watch.Add(ReadOnlySpan<short>.Empty));
        Assert.False(watch.IsLost);
    }
}
