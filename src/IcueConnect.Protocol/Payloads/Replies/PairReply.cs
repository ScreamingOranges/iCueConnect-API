using IcueConnect.Protocol.Constants;

namespace IcueConnect.Protocol.Payloads.Replies;

/// <summary>The payload of a successful pair reply.</summary>
/// <param name="Token">The phone's secret token, 43 base64url characters. The phone sends it in every authenticate request.</param>
/// <exception cref="ArgumentException"><paramref name="Token"/> is not 43 base64url characters.</exception>
public sealed record PairReply(string Token)
{
    /// <summary>The phone's secret token.</summary>
    public string Token { get; } = Base64UrlText.Require(Token, SecretLengths.TokenChars, nameof(Token));

    // Keeps the token out of ToString(), and so out of logs.
    public override string ToString()
    {
        return "PairReply { Token = (hidden) }";
    }
}
