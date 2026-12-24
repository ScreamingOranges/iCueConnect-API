using System.Text.Json;

namespace IcueConnect.Protocol.Tests.Helpers;

/// <summary>Reads a fixture into the C# types and writes it back, the way the PC reads and writes messages.</summary>
internal static class FixtureRoundTrip
{
    public static string Write(string fixtureFileName)
    {
        string json = ProtocolFiles.ReadFixture(fixtureFileName);
        string messageName = ProtocolFiles.MessageName(fixtureFileName);

        if (ProtocolFiles.IsReply(messageName))
        {
            return WriteReply(json, ProtocolFiles.RequestTypeOf(messageName));
        }

        ParseResult result = MessageSerializer.Parse(json);
        Assert.True(result.Succeeded, result.Error?.Message);

        return MessageSerializer.Serialize(result.Id, result.Payload);
    }

    private static string WriteReply(string json, string requestType)
    {
        ReplyMessage? reply = JsonSerializer.Deserialize(json, ProtocolJsonContext.Default.ReplyMessage);
        Assert.NotNull(reply);

        if (!reply.Ok)
        {
            Assert.NotNull(reply.Error);
            return MessageSerializer.Serialize(ReplyMessage.Failure(reply.Id, reply.Error));
        }

        if (!MessageRegistry.TryGetReplyPayloadType(requestType, out Type? payloadType))
        {
            return MessageSerializer.Serialize(ReplyMessage.Success(reply.Id));
        }

        object? payload = JsonSerializer.Deserialize(reply.Payload, ProtocolJsonContext.Default.GetTypeInfo(payloadType)!);
        Assert.NotNull(payload);

        return MessageSerializer.Serialize(ReplyMessage.Success(reply.Id, MessageSerializer.ToPayload(payload)));
    }
}
