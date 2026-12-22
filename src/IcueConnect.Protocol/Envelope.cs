using System.Text;
using System.Text.Json;

namespace IcueConnect.Protocol;

/// <summary>
/// The wrapper every message uses, in both directions. <see cref="Payload"/> stays raw JSON
/// until the message's type is known, so a message with an unknown type still reads.
/// </summary>
/// <param name="V">The major version of the protocol contract the envelope's message follows.</param>
/// <param name="Id">
/// A UUID the sender makes for each new message. Kept as the exact string received, so a reply
/// echoes it unchanged, even an id in uppercase or one that is not a valid UUID.
/// </param>
/// <param name="Type">Which message this is, for example setColor.</param>
/// <param name="Payload">The message's own fields; an empty object when it has none.</param>
public sealed record Envelope(int V, string Id, string Type, JsonElement Payload)
{
    /// <summary>The value of <see cref="V"/> this version of the contract writes.</summary>
    public const int CurrentVersion = 1;

    /// <summary>The values of <see cref="V"/> this PC app reads. Any other gets unsupportedVersion.</summary>
    public static IReadOnlyList<int> SupportedVersions { get; } = [CurrentVersion];

    // The raw payload can hold a token or pairing code, so ToString() leaves it out.
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("V = ").Append(V).Append(", Id = ").Append(Id).Append(", Type = ").Append(Type).Append(", Payload = (hidden)");
        return true;
    }
}
