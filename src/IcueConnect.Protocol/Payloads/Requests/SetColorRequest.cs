using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>setColor: sets one device, or all of them, to one color.</summary>
/// <param name="Target"><c>"all"</c> for every device, or one device's id.</param>
/// <param name="Rgb">The color.</param>
public sealed record SetColorRequest(string Target, Rgb Rgb);
