using System.Text.Json.Nodes;

using IcueConnect.Protocol.Constants;

namespace IcueConnect.Protocol.Tests;

public sealed class FixtureTests
{
    private const string SetColorId = "3f2a9c1e-5b7d-4e8a-9c21-7d4e5f6a8b04";

    [Theory]
    [MemberData(nameof(ProtocolFiles.Fixtures), MemberType = typeof(ProtocolFiles))]
    public void EveryFixtureReadsAndWritesBackIdentically(string fixture)
    {
        string written = FixtureRoundTrip.Write(fixture);

        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(ProtocolFiles.ReadFixture(fixture)), JsonNode.Parse(written)),
            $"{fixture} came back as {written}");
    }

    [Fact]
    public void UnknownTypeGetsUnknownTypeWithTheRequestId()
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["type"] = "fadeOut";

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.UnknownType, SetColorId);
    }

    [Theory]
    [InlineData("setColorRequest.json", "target")]
    [InlineData("setColorRequest.json", "rgb")]
    [InlineData("pulseRequest.json", "durationMs")]
    [InlineData("pairRequest.json", "code")]
    [InlineData("helloRequest.json", "token")]
    public void MissingFieldGetsBadRequest(string fixture, string field)
    {
        JsonObject message = Fixture(fixture);
        message["payload"]!.AsObject().Remove(field);

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.BadRequest, message["id"]!.GetValue<string>());
    }

    [Theory]
    [InlineData("setColorRequest.json", "rgb", "[256, 0, 0]")]
    [InlineData("setColorRequest.json", "rgb", "[-1, 0, 0]")]
    [InlineData("setColorRequest.json", "rgb", "[1, 2]")]
    [InlineData("setColorRequest.json", "rgb", "[1, 2, 3, 4]")]
    [InlineData("setColorRequest.json", "rgb", "[1.5, 2, 3]")]
    [InlineData("pulseRequest.json", "durationMs", "99")]
    [InlineData("pulseRequest.json", "durationMs", "10001")]
    [InlineData("pulseRequest.json", "durationMs", "\"2000\"")]
    [InlineData("pairRequest.json", "code", "\"tooShort\"")]
    [InlineData("helloRequest.json", "token", "\"Hc4Vt9pQ2xLmZ7rWk3Ns8yBfJ6dGa1eUo5iTqXv0C+M\"")]
    [InlineData("setColorRequest.json", "target", "null")]
    public void OutOfRangeValueGetsBadRequest(string fixture, string field, string value)
    {
        JsonObject message = Fixture(fixture);
        message["payload"]![field] = JsonNode.Parse(value);

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.BadRequest, message["id"]!.GetValue<string>());
    }

    [Fact]
    public void UnsupportedVersionGetsUnsupportedVersionWithSupportedVersions()
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["v"] = 2;

        ParseResult result = MessageSerializer.Parse(message.ToJsonString());

        ReplyError error = AssertError(result, ErrorCodes.UnsupportedVersion, SetColorId);
        Assert.Equal([Envelope.CurrentVersion], error.SupportedVersions);
    }

    [Fact]
    public void UnknownFieldIsIgnored()
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["payload"]!["brightness"] = 80;
        message["sentAt"] = "2026-12-21T10:00:00Z";

        Assert.True(MessageSerializer.Parse(message.ToJsonString()).Succeeded);
    }

    [Fact]
    public void InvalidJsonGetsBadRequestWithoutAnId()
    {
        AssertError(MessageSerializer.Parse("{ not json"), ErrorCodes.BadRequest, null);
    }

    [Fact]
    public void IdThatIsNotAUuidGetsBadRequestWithThatId()
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["id"] = "not-a-uuid";

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.BadRequest, "not-a-uuid");
    }

    private static JsonObject Fixture(string fileName)
    {
        return JsonNode.Parse(ProtocolFiles.ReadFixture(fileName))!.AsObject();
    }

    private static ReplyError AssertError(ParseResult result, string code, string? id)
    {
        Assert.False(result.Succeeded);
        Assert.NotNull(result.Error);
        Assert.Equal(code, result.Error.Code);
        Assert.Equal(id, result.Id);

        return result.Error;
    }
}