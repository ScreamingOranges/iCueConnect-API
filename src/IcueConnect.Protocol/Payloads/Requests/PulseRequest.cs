using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>pulse: fades every device up to a color and back down, for a notification.</summary>
/// <param name="Rgb">The color.</param>
/// <param name="DurationMs">The whole pulse in milliseconds, fading up then down: 2000 is what the phone sends for notifications.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="DurationMs"/> is outside <see cref="MinDurationMs"/> to <see cref="MaxDurationMs"/>.</exception>
public sealed record PulseRequest(Rgb Rgb, int DurationMs)
{
    /// <summary>The shortest pulse, in milliseconds.</summary>
    public const int MinDurationMs = 100;

    /// <summary>The longest pulse, in milliseconds.</summary>
    public const int MaxDurationMs = 10_000;

    /// <summary>The whole pulse in milliseconds, fading up then down.</summary>
    public int DurationMs { get; } = RequireDuration(DurationMs);

    private static int RequireDuration(int durationMs)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(durationMs, MinDurationMs, nameof(DurationMs));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(durationMs, MaxDurationMs, nameof(DurationMs));

        return durationMs;
    }
}
