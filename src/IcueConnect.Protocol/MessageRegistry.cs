using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

using IcueConnect.Protocol.Payloads.Events;
using IcueConnect.Protocol.Payloads.Replies;
using IcueConnect.Protocol.Payloads.Requests;

namespace IcueConnect.Protocol;

/// <summary>
/// Maps each message <c>type</c> to its payload record, matching the operations in
/// <c>protocol/asyncapi.yaml</c>. Adding a message means adding its line here.
/// </summary>
public static class MessageRegistry
{
    // Phone requests.
    private static readonly FrozenDictionary<string, Type> RequestPayloadTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["pair"] = typeof(PairRequest),
        ["authenticate"] = typeof(AuthenticateRequest),
        ["listDevices"] = typeof(ListDevicesRequest),
        ["setColor"] = typeof(SetColorRequest),
        ["pulse"] = typeof(PulseRequest),
        ["reset"] = typeof(ResetRequest),
        ["test"] = typeof(TestRequest),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    // PC events.
    private static readonly FrozenDictionary<string, Type> EventPayloadTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["devicesChanged"] = typeof(DevicesChangedEvent),
        ["testNotice"] = typeof(TestNoticeEvent),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    // Only requests whose successful reply carries fields; the others reply with an empty payload.
    private static readonly FrozenDictionary<string, Type> ReplyPayloadTypes = new Dictionary<string, Type>(StringComparer.Ordinal)
    {
        ["pair"] = typeof(PairReply),
        ["authenticate"] = typeof(AuthenticateReply),
        ["listDevices"] = typeof(ListDevicesReply),
    }.ToFrozenDictionary(StringComparer.Ordinal);

    // Requests and events together. ToFrozenDictionary throws if a type is listed in both.
    private static readonly FrozenDictionary<string, Type> PayloadTypes =
        RequestPayloadTypes.Concat(EventPayloadTypes).ToFrozenDictionary(StringComparer.Ordinal);

    private static readonly FrozenDictionary<Type, string> MessageTypes =
        PayloadTypes.ToFrozenDictionary(entry => entry.Value, entry => entry.Key);

    /// <summary>Every registered message type, requests and events.</summary>
    public static IReadOnlyCollection<string> Types => PayloadTypes.Keys;

    /// <summary>Finds the payload record for a message type, such as <see cref="SetColorRequest"/> for setColor.</summary>
    /// <returns>false when the type is unknown; the PC then replies unknownType.</returns>
    public static bool TryGetPayloadType(string type, [NotNullWhen(true)] out Type? payloadType)
    {
        ArgumentNullException.ThrowIfNull(type);

        return PayloadTypes.TryGetValue(type, out payloadType);
    }

    /// <summary>Finds the payload record of a successful reply to a request type, such as <see cref="PairReply"/> for pair.</summary>
    /// <returns>false when the reply carries no fields, or the request type is unknown.</returns>
    public static bool TryGetReplyPayloadType(string requestType, [NotNullWhen(true)] out Type? replyPayloadType)
    {
        ArgumentNullException.ThrowIfNull(requestType);

        return ReplyPayloadTypes.TryGetValue(requestType, out replyPayloadType);
    }

    /// <summary>Finds the message type for a payload record, such as devicesChanged for <see cref="DevicesChangedEvent"/>.</summary>
    /// <returns>false when the record is not a registered request or event payload.</returns>
    public static bool TryGetMessageType(Type payloadType, [NotNullWhen(true)] out string? type)
    {
        ArgumentNullException.ThrowIfNull(payloadType);

        return MessageTypes.TryGetValue(payloadType, out type);
    }
}
