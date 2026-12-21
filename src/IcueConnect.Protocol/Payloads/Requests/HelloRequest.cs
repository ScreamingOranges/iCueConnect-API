namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>hello: the first message of every connection after pairing.</summary>
/// <param name="Token">The token from the pair reply.</param>
/// <param name="PhoneName">The phone's name, shown on the PC.</param>
/// <param name="AppVersion">The Android app's version, for logs.</param>
public sealed record HelloRequest(string Token, string PhoneName, string AppVersion);