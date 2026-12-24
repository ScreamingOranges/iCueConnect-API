namespace IcueConnect.Protocol.Payloads.Events;

/// <summary>testNotice: sent by the PC when the tray's Test item runs. No reply.</summary>
/// <param name="Message">The text the phone shows.</param>
public sealed record TestNoticeEvent(string Message);
