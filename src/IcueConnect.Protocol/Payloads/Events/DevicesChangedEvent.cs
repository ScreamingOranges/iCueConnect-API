using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Payloads.Events;

/// <summary>devicesChanged: sent by the PC when a device connects or disconnects. No reply.</summary>
/// <param name="Devices">The new device list, in no fixed order.</param>
public sealed record DevicesChangedEvent(IReadOnlyList<Device> Devices);
