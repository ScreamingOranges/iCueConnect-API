using System.Text;
using System.Text.Json.Nodes;

using IcueConnect.Protocol.Constants;
using IcueConnect.Protocol.Payloads.Replies;
using IcueConnect.Protocol.Payloads.Requests;
using IcueConnect.Protocol.Tests.Helpers;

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
    [InlineData("authenticateRequest.json", "token")]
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
    [InlineData("pulseRequest.json", "durationMs", "2000.5")]
    [InlineData("pairRequest.json", "code", "\"tooShort\"")]
    [InlineData("authenticateRequest.json", "token", "\"Hc4Vt9pQ2xLmZ7rWk3Ns8yBfJ6dGa1eUo5iTqXv0C+M\"")]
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

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("99999999999")]
    [InlineData("\"1\"")]
    [InlineData("null")]
    public void VersionThatIsNotAWholeNumberFromOneUpGetsBadRequest(string value)
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["v"] = JsonNode.Parse(value);

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.BadRequest, SetColorId);
    }

    [Fact]
    public void WholeNumbersWithAZeroFractionAreAccepted()
    {
        JsonObject message = Fixture("pulseRequest.json");
        // Parsed from text, because JsonNode writes the C# number 1.0 as 1.
        message["v"] = JsonNode.Parse("1.0");
        message["payload"]!["durationMs"] = JsonNode.Parse("2000.0");
        message["payload"]!["rgb"] = JsonNode.Parse("[255.0, 0, 1e2]");

        ParseResult result = MessageSerializer.Parse(message.ToJsonString());

        Assert.True(result.Succeeded, result.Error?.Message);
        PulseRequest pulse = Assert.IsType<PulseRequest>(result.Payload);
        Assert.Equal(2000, pulse.DurationMs);
        Assert.Equal(100, pulse.Rgb.B);
    }

    [Fact]
    public void NewerVersionWithAnotherIdFormatGetsUnsupportedVersion()
    {
        JsonObject message = Fixture("setColorRequest.json");
        message["v"] = 2;
        message["id"] = "01J9Z3K8QW7R5V2N4X6Y8Z0A1B";

        AssertError(MessageSerializer.Parse(message.ToJsonString()), ErrorCodes.UnsupportedVersion, "01J9Z3K8QW7R5V2N4X6Y8Z0A1B");
    }

    [Fact]
    public void InvalidUtf8InTheIdGetsBadRequestInsteadOfThrowing()
    {
        byte[] message = Utf8WithInvalidBytes("{\"v\":1,\"id\":\"", "\",\"type\":\"reset\",\"payload\":{}}");

        AssertError(MessageSerializer.Parse(message), ErrorCodes.BadRequest, null);
    }

    [Fact]
    public void InvalidUtf8InTheTypeGetsBadRequestWithTheId()
    {
        byte[] message = Utf8WithInvalidBytes($"{{\"v\":1,\"id\":\"{SetColorId}\",\"type\":\"", "\",\"payload\":{}}");

        AssertError(MessageSerializer.Parse(message), ErrorCodes.BadRequest, SetColorId);
    }

    // Escaped in the JSON, the surrogate is invalid text: badRequest. As a raw character it is
    // turned into U+FFFD while the string is read, which is just an unknown type. Neither throws.
    [Theory]
    [InlineData("\\ud800", ErrorCodes.BadRequest)]
    [InlineData("\ud800", ErrorCodes.UnknownType)]
    public void UnpairedSurrogateIsRefusedInsteadOfThrowing(string surrogate, string code)
    {
        string message = $"{{\"v\":1,\"id\":\"{SetColorId}\",\"type\":\"{surrogate}\",\"payload\":{{}}}}";

        AssertError(MessageSerializer.Parse(message), code, SetColorId);
    }

    [Fact]
    public void SecretsStayOutOfToString()
    {
        string token = new('A', SecretLengths.TokenChars);
        string code = new('B', SecretLengths.PairingCodeChars);
        ParseResult authenticate = MessageSerializer.Parse(ProtocolFiles.ReadFixture("authenticateRequest.json"));
        Assert.True(authenticate.Succeeded);

        string[] printed =
        [
            new AuthenticateRequest(token, "Pixel 9", "2.0.0").ToString(),
            new PairRequest(code, "Pixel 9").ToString(),
            new PairReply(token).ToString(),
            ReplyMessage.Success(SetColorId, MessageSerializer.ToPayload(new PairReply(token))).ToString(),
            authenticate.ToString(),
        ];

        Assert.All(printed, text => Assert.DoesNotContain(token, text, StringComparison.Ordinal));
        Assert.All(printed, text => Assert.DoesNotContain(code, text, StringComparison.Ordinal));
        Assert.DoesNotContain(((AuthenticateRequest)authenticate.Payload).Token, authenticate.ToString(), StringComparison.Ordinal);
    }

    // A message whose string value at the gap is the invalid UTF-8 bytes 0xC3 0x28.
    private static byte[] Utf8WithInvalidBytes(string before, string after)
    {
        return [.. Encoding.UTF8.GetBytes(before), 0xC3, 0x28, .. Encoding.UTF8.GetBytes(after)];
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
