namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>pair: sent by the phone the first time only.</summary>
/// <param name="Code">The one-time pairing code from the PC's QR code.</param>
/// <param name="PhoneName">The phone's name, shown on the PC.</param>
public sealed record PairRequest(string Code, string PhoneName);