using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>pulse: fades every device up to a color and back down, for a notification.</summary>
/// <param name="Rgb">The color.</param>
/// <param name="DurationMs">The whole pulse in milliseconds, fading up then down. 100 to 10 000.</param>
public sealed record PulseRequest(Rgb Rgb, int DurationMs);