namespace IcueConnect.Protocol.Payloads.Replies;

/// <summary>The payload of a successful authenticate reply.</summary>
/// <param name="PcName">The PC's name from its Settings.</param>
/// <param name="ProtocolVersion">The full contract version the PC implements, for example 1.0.0.</param>
public sealed record AuthenticateReply(string PcName, string ProtocolVersion);
