using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Payloads.Replies;

/// <summary>The payload of a successful listDevices reply.</summary>
/// <param name="Devices">Every device iCUE reports, in no fixed order.</param>
public sealed record ListDevicesReply(IReadOnlyList<Device> Devices);
