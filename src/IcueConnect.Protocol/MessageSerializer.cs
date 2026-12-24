using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

using IcueConnect.Protocol.Constants;

namespace IcueConnect.Protocol;

/// <summary>
/// Reads and writes protocol messages. Reading is two steps: first <c>v</c>, <c>id</c> and
/// <c>type</c>, so every error can echo the id; then the payload, into the record that
/// <see cref="MessageRegistry"/> gives for the type.
/// </summary>
public static class MessageSerializer
{
    /// <summary>Reads a request or an event.</summary>
    public static ParseResult Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        JsonElement root;
        try
        {
            root = JsonElement.Parse(json);
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            return ParseResult.Failure(null, BadRequest("The message is not valid JSON."));
        }

        return Parse(root);
    }

    /// <summary>Reads a request or an event from UTF-8 bytes, as a WebSocket delivers it.</summary>
    public static ParseResult Parse(ReadOnlySpan<byte> utf8Json)
    {
        JsonElement root;
        try
        {
            root = JsonElement.Parse(utf8Json);
        }
        catch (JsonException)
        {
            return ParseResult.Failure(null, BadRequest("The message is not valid JSON."));
        }

        return Parse(root);
    }

    /// <summary>Writes a request or an event: the envelope around <paramref name="payload"/>, with its type from the registry.</summary>
    /// <exception cref="ArgumentException">The payload's record is not a registered request or event.</exception>
    public static string Serialize(string id, object payload)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(payload);

        if (!MessageRegistry.TryGetMessageType(payload.GetType(), out string? type))
        {
            throw new ArgumentException($"{payload.GetType().Name} is not a registered request or event payload.", nameof(payload));
        }

        Envelope envelope = new(Envelope.CurrentVersion, id, type, ToPayload(payload));
        return JsonSerializer.Serialize(envelope, ProtocolJsonContext.Default.Envelope);
    }

    /// <summary>Writes a reply.</summary>
    public static string Serialize(ReplyMessage reply)
    {
        ArgumentNullException.ThrowIfNull(reply);

        return JsonSerializer.Serialize(reply, ProtocolJsonContext.Default.ReplyMessage);
    }

    /// <summary>Writes a payload record as the JSON that goes in a message's payload, such as for <see cref="ReplyMessage.Success(string, JsonElement)"/>.</summary>
    public static JsonElement ToPayload(object payload)
    {
        ArgumentNullException.ThrowIfNull(payload);

        return JsonSerializer.SerializeToElement(payload, TypeInfo(payload.GetType()));
    }

    private static ParseResult Parse(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object)
        {
            return ParseResult.Failure(null, BadRequest("The message must be a JSON object."));
        }

        // Step 1: the envelope. The id comes first, so every later error can echo it, and v
        // before the id's format, so a newer version with another id format still gets
        // unsupportedVersion.
        if (!TryGetString(root, "id", out string? id))
        {
            return ParseResult.Failure(null, BadRequest("id is missing or not a string."));
        }

        if (!TryGetInt(root, "v", out int v) || v < 1)
        {
            return ParseResult.Failure(id, BadRequest("v must be a whole number from 1 up."));
        }

        if (!Envelope.SupportedVersions.Contains(v))
        {
            string message = $"This PC app does not support v {v}.";
            return ParseResult.Failure(id, new ReplyError(ErrorCodes.UnsupportedVersion, message, Envelope.SupportedVersions));
        }

        if (!Guid.TryParseExact(id, "D", out _))
        {
            return ParseResult.Failure(id, BadRequest("id must be a UUID."));
        }

        if (!TryGetString(root, "type", out string? type) || type.Length == 0)
        {
            return ParseResult.Failure(id, BadRequest("type is missing or empty."));
        }

        if (!MessageRegistry.TryGetPayloadType(type, out Type? payloadType))
        {
            return ParseResult.Failure(id, new ReplyError(ErrorCodes.UnknownType, $"Unknown message type {type}."));
        }

        if (!root.TryGetProperty("payload", out JsonElement payloadElement) || payloadElement.ValueKind != JsonValueKind.Object)
        {
            return ParseResult.Failure(id, BadRequest("payload is missing or not an object."));
        }

        // Step 2: the payload, into its record. The records reject values outside their limits.
        object? payload;
        try
        {
            payload = JsonSerializer.Deserialize(payloadElement, TypeInfo(payloadType));
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException or InvalidOperationException)
        {
            return ParseResult.Failure(id, BadRequest($"The {type} payload is not valid: {exception.Message}"));
        }

        if (payload is null)
        {
            return ParseResult.Failure(id, BadRequest($"The {type} payload is not valid."));
        }

        return ParseResult.Success(new Envelope(v, id, type, payloadElement), payload);
    }

    /// <summary>Reads a whole number property, such as 1 or 1.0; false when it is missing or not a whole number.</summary>
    private static bool TryGetInt(JsonElement element, string name, out int value)
    {
        value = 0;
        return element.TryGetProperty(name, out JsonElement property)
            && WholeNumber.TryGet(property, out value);
    }

    /// <summary>Reads a string property; false when it is missing, not a string, or not valid text.</summary>
    private static bool TryGetString(JsonElement element, string name, [NotNullWhen(true)] out string? value)
    {
        value = null;
        if (!element.TryGetProperty(name, out JsonElement property) || property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        try
        {
            value = property.GetString();
        }
        catch (InvalidOperationException)
        {
            // Invalid UTF-8 or an unpaired surrogate inside the string.
            return false;
        }

        return value is not null;
    }

    private static JsonTypeInfo TypeInfo(Type type)
    {
        return ProtocolJsonContext.Default.GetTypeInfo(type)
            ?? throw new ArgumentException($"{type.Name} is not in ProtocolJsonContext.", nameof(type));
    }

    private static ReplyError BadRequest(string message)
    {
        return new ReplyError(ErrorCodes.BadRequest, message);
    }
}
