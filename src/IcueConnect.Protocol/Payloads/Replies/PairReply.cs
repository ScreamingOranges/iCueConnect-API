namespace IcueConnect.Protocol.Payloads.Replies;

/// <summary>The payload of a successful pair reply.</summary>
/// <param name="Token">The phone's secret token. The phone sends it in every hello.</param>
public sealed record PairReply(string Token);