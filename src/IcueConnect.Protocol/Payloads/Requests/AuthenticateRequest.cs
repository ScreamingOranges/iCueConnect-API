using System.Text;

using IcueConnect.Protocol.Constants;

namespace IcueConnect.Protocol.Payloads.Requests;

/// <summary>authenticate: the first message of every connection after pairing.</summary>
/// <param name="Token">The token from the pair reply: 43 base64url characters.</param>
/// <param name="PhoneName">The phone's name, shown on the PC.</param>
/// <param name="AppVersion">The Android app's version, for logs.</param>
/// <exception cref="ArgumentException"><paramref name="Token"/> is not 43 base64url characters.</exception>
public sealed record AuthenticateRequest(string Token, string PhoneName, string AppVersion)
{
    /// <summary>The token from the pair reply.</summary>
    public string Token { get; } = Base64UrlText.Require(Token, SecretLengths.TokenChars, nameof(Token));

    // Keeps the token out of ToString(), and so out of logs.
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Token = (hidden), PhoneName = ").Append(PhoneName).Append(", AppVersion = ").Append(AppVersion);
        return true;
    }
}
