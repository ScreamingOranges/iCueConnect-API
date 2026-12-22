using System.Text;

using IcueConnect.Protocol.Constants;

namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>pair: sent by the phone the first time only.</summary>
/// <param name="Code">The one-time pairing code from the PC's QR code: 22 base64url characters.</param>
/// <param name="PhoneName">The phone's name, shown on the PC.</param>
/// <exception cref="ArgumentException"><paramref name="Code"/> is not 22 base64url characters.</exception>
public sealed record PairRequest(string Code, string PhoneName)
{
    /// <summary>The one-time pairing code from the PC's QR code.</summary>
    public string Code { get; } = Base64UrlText.Require(Code, SecretLengths.PairingCodeChars, nameof(Code));

    // Keeps the code out of ToString(), and so out of logs.
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Code = (hidden), PhoneName = ").Append(PhoneName);
        return true;
    }
}
