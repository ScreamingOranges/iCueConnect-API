using System.Text;
using System.Text.Json;

namespace IcueConnect.Protocol;

/// <summary>
/// The reply to a request: the envelope plus <see cref="Ok"/> and <see cref="Error"/>, with the
/// request's id. Build one with <see cref="Success"/> or <see cref="Failure"/>, which keep ok,
/// error and payload consistent.
/// </summary>
/// <param name="V">The major version of the protocol contract the reply follows.</param>
/// <param name="Id">The id of the request this replies to.</param>
/// <param name="Type">Always <see cref="MessageType"/>.</param>
/// <param name="Ok">true when the PC accepted the request, false when it refused it or it failed.</param>
/// <param name="Error">Why the request failed; null when <see cref="Ok"/> is true.</param>
/// <param name="Payload">The reply's fields on success; an empty object on failure.</param>
public sealed record ReplyMessage(int V, string Id, string Type, bool Ok, ReplyError? Error, JsonElement Payload)
{
    /// <summary>The type of every reply.</summary>
    public const string MessageType = "reply";

    private static readonly JsonElement EmptyPayload = JsonElement.Parse("{}");

    /// <summary>A successful reply to the request with <paramref name="id"/>.</summary>
    public static ReplyMessage Success(string id, JsonElement payload)
    {
        return new ReplyMessage(Envelope.CurrentVersion, id, MessageType, true, null, payload);
    }

    /// <summary>A successful reply with no fields.</summary>
    public static ReplyMessage Success(string id)
    {
        return Success(id, EmptyPayload);
    }

    /// <summary>A failed reply to the request with <paramref name="id"/>, with an empty payload.</summary>
    public static ReplyMessage Failure(string id, ReplyError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ReplyMessage(Envelope.CurrentVersion, id, MessageType, false, error, EmptyPayload);
    }

    // The raw payload can hold a token (the pair reply), so ToString() leaves it out.
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("V = ").Append(V).Append(", Id = ").Append(Id).Append(", Type = ").Append(Type)
            .Append(", Ok = ").Append(Ok).Append(", Error = ").Append(Error).Append(", Payload = (hidden)");
        return true;
    }
}
