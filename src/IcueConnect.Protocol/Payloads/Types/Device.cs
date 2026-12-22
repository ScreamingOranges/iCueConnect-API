namespace IcueConnect.Protocol.Payloads.Types;

/// <summary>A Corsair lighting device connected to the PC, as iCUE reports it.</summary>
/// <param name="Id">The iCUE device ID, for example <c>{afc8b5e1-...}</c>. setColor targets a device by this.</param>
/// <param name="Name">The device's model name from iCUE.</param>
/// <param name="Type">The iCUE device type, for example Cooler. Not an enum, so a type added by a newer iCUE still reads.</param>
/// <param name="LedCount">How many LEDs the device has.</param>
public sealed record Device(string Id, string Name, string Type, int LedCount);
