using System.Text.Json;
using System.Text.Json.Serialization;

using IcueConnect.Protocol.Payloads.Events;
using IcueConnect.Protocol.Payloads.Replies;
using IcueConnect.Protocol.Payloads.Requests;

namespace IcueConnect.Protocol;

/// <summary>
/// Source-generated JSON reading and writing for every protocol type. camelCase names; a
/// missing field or a null in a non-null field is an error; unknown fields are ignored.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(Envelope))]
[JsonSerializable(typeof(ReplyMessage))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(PairRequest))]
[JsonSerializable(typeof(HelloRequest))]
[JsonSerializable(typeof(ListDevicesRequest))]
[JsonSerializable(typeof(SetColorRequest))]
[JsonSerializable(typeof(PulseRequest))]
[JsonSerializable(typeof(ResetRequest))]
[JsonSerializable(typeof(TestRequest))]
[JsonSerializable(typeof(PairReply))]
[JsonSerializable(typeof(HelloReply))]
[JsonSerializable(typeof(ListDevicesReply))]
[JsonSerializable(typeof(DevicesChangedEvent))]
[JsonSerializable(typeof(TestNoticeEvent))]
public sealed partial class ProtocolJsonContext : JsonSerializerContext;