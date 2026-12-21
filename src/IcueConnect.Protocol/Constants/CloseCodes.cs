namespace IcueConnect.Protocol.Constants;

/// <summary>
/// The WebSocket close codes the PC uses when it closes a connection on purpose, matching the
/// Close codes section of <c>protocol/asyncapi.yaml</c>. Any other close means reconnect with a growing delay.
/// </summary>
public static class CloseCodes
{
    /// <summary>The token is unknown. The phone deletes its token and asks to pair again.</summary>
    public const int Unauthorized = 4001;

    /// <summary>The PC unpaired this phone, or a new phone paired. The phone deletes its token and asks to pair again.</summary>
    public const int Unpaired = 4002;

    /// <summary>A newer connection from the same phone took over. The phone keeps its token.</summary>
    public const int Replaced = 4003;

    /// <summary>The first message did not arrive in time. The phone reconnects.</summary>
    public const int HandshakeTimeout = 4004;
}