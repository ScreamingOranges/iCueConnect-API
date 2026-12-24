using System.Text.Json;
using System.Text.Json.Serialization;

using IcueConnect.Protocol.Converters;
using IcueConnect.Protocol.Payloads.Events;
using IcueConnect.Protocol.Payloads.Replies;
using IcueConnect.Protocol.Payloads.Requests;

namespace IcueConnect.Protocol;

/// <summary>
/// Converts the protocol records to JSON and back. The compiler writes the conversion code for
/// every type listed below, so the class itself is empty. The app uses it through
/// <see cref="MessageSerializer"/>.
/// </summary>
/// <remarks>
/// To add a message, list its payload record here and in <see cref="MessageRegistry"/>.
/// Unknown fields are ignored, so a newer app can add a field without breaking an older one.
/// </remarks>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, // PhoneName in C# is phoneName in JSON.
    RespectNullableAnnotations = true,                      // null in a non-null field is an error.
    RespectRequiredConstructorParameters = true,            // A missing required field is an error.
    Converters = [typeof(WholeNumberJsonConverter)])]       // 2000.0 is read as the whole number 2000.

// The wrappers around every message, and the raw JSON they hold as payload.
[JsonSerializable(typeof(Envelope))]
[JsonSerializable(typeof(ReplyMessage))]
[JsonSerializable(typeof(JsonElement))]

// Phone requests.
[JsonSerializable(typeof(PairRequest))]
[JsonSerializable(typeof(AuthenticateRequest))]
[JsonSerializable(typeof(ListDevicesRequest))]
[JsonSerializable(typeof(SetColorRequest))]
[JsonSerializable(typeof(PulseRequest))]
[JsonSerializable(typeof(ResetRequest))]
[JsonSerializable(typeof(TestRequest))]

// Replies that carry fields.
[JsonSerializable(typeof(PairReply))]
[JsonSerializable(typeof(AuthenticateReply))]
[JsonSerializable(typeof(ListDevicesReply))]

// PC events.
[JsonSerializable(typeof(DevicesChangedEvent))]
[JsonSerializable(typeof(TestNoticeEvent))]
public sealed partial class ProtocolJsonContext : JsonSerializerContext;
