namespace IcueConnect.Protocol.Constants;

/// <summary>
/// Lengths of the secrets in the contract, written as base64url without padding,
/// matching the patterns in <c>protocol/schemas/payloads/</c>.
/// </summary>
public static class SecretLengths
{
    /// <summary>The pairing code: 16 random bytes, 22 characters.</summary>
    public const int PairingCodeChars = 22;

    /// <summary>The token: 32 random bytes, 43 characters.</summary>
    public const int TokenChars = 43;
}
