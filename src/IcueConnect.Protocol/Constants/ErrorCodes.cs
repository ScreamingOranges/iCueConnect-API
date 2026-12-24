namespace IcueConnect.Protocol.Constants;

/// <summary>
/// The error codes the PC sends in a failed reply's <c>error.code</c>, matching
/// <c>protocol/schemas/reply.json</c>. A phone treats any other code as a generic failure.
/// </summary>
public static class ErrorCodes
{
    /// <summary>An authenticate request with an unknown token, or a pair request when no pairing window is open or the code is wrong, expired or used.</summary>
    public const string Unauthorized = "unauthorized";

    /// <summary>The message is malformed: a missing field, a wrong type, or a value outside its limits.</summary>
    public const string BadRequest = "badRequest";

    /// <summary>The PC does not know the message's type.</summary>
    public const string UnknownType = "unknownType";

    /// <summary>setColor's target is not a device the PC knows.</summary>
    public const string DeviceNotFound = "deviceNotFound";

    /// <summary>iCUE is not running (SDK session state Timeout).</summary>
    public const string IcueUnavailable = "icueUnavailable";

    /// <summary>iCUE is running, but its iCUE SDK setting is off (SDK session state ConnectionRefused).</summary>
    public const string IcueSdkDisabled = "icueSdkDisabled";

    /// <summary>The PC does not support the message's v. The error carries supportedVersions.</summary>
    public const string UnsupportedVersion = "unsupportedVersion";

    /// <summary>An unexpected error on the PC. It is logged, and the connection stays open.</summary>
    public const string InternalError = "internalError";

    /// <summary>Every code above, so a test can check them against the contract.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Unauthorized,
        BadRequest,
        UnknownType,
        DeviceNotFound,
        IcueUnavailable,
        IcueSdkDisabled,
        UnsupportedVersion,
        InternalError,
    ];
}
