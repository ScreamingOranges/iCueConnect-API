using System.Diagnostics.CodeAnalysis;

namespace IcueConnect.Protocol;

/// <summary>
/// The result of <see cref="MessageSerializer.Parse(string)"/>: the message and its payload
/// record, or the error to reply with and the request's id when it could be read.
/// </summary>
public sealed record ParseResult
{
    private ParseResult(Envelope? envelope, object? payload, string? id, ReplyError? error)
    {
        Envelope = envelope;
        Payload = payload;
        Id = id;
        Error = error;
    }

    /// <summary>The message's envelope; null on failure.</summary>
    public Envelope? Envelope { get; }

    /// <summary>The payload record, such as a SetColorRequest; null on failure.</summary>
    public object? Payload { get; }

    /// <summary>The message's id, also on failure when it could be read; reply with it.</summary>
    public string? Id { get; }

    /// <summary>Why the message was refused; null on success.</summary>
    public ReplyError? Error { get; }

    /// <summary>true when the message and its payload were read.</summary>
    [MemberNotNullWhen(true, nameof(Envelope), nameof(Payload), nameof(Id))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool Succeeded => Error is null;

    /// <summary>A message that was read.</summary>
    public static ParseResult Success(Envelope envelope, object payload)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(payload);

        return new ParseResult(envelope, payload, envelope.Id, null);
    }

    /// <summary>A message that was refused, with the id to reply with when it is known.</summary>
    public static ParseResult Failure(string? id, ReplyError error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new ParseResult(null, null, id, error);
    }
}
