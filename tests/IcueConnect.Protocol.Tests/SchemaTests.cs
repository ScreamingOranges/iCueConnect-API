using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

using IcueConnect.Protocol.Constants;
using IcueConnect.Protocol.Tests.Helpers;

using Json.Schema;

namespace IcueConnect.Protocol.Tests;

public sealed partial class SchemaTests
{
    private static readonly EvaluationOptions Evaluation = new() { OutputFormat = OutputFormat.List };

    [Theory]
    [MemberData(nameof(ProtocolFiles.Fixtures), MemberType = typeof(ProtocolFiles))]
    public void EveryFixturePassesItsSchema(string fixture)
    {
        AssertValid(fixture, ProtocolFiles.ReadFixture(fixture));
    }

    [Theory]
    [MemberData(nameof(ProtocolFiles.Fixtures), MemberType = typeof(ProtocolFiles))]
    public void EveryRecordWrittenFromAFixturePassesItsSchema(string fixture)
    {
        AssertValid(fixture, FixtureRoundTrip.Write(fixture));
    }

    [Fact]
    public void EveryMessageInTheContractHasAFixture()
    {
        HashSet<string> withFixture = [.. ProtocolFiles.Fixtures.Select(row => ProtocolFiles.MessageName(row.Data))];

        Assert.All(ProtocolFiles.ContractMessageNames(), name => Assert.Contains(name, withFixture));
    }

    [Fact]
    public void MessageRegistryHasEveryTypeInTheContract()
    {
        IEnumerable<string> contractTypes = TypeConstPattern().Matches(ProtocolFiles.ReadContract()).Select(match => match.Groups[1].Value);

        Assert.Equal(contractTypes.Order(StringComparer.Ordinal), MessageRegistry.Types.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void ErrorCodesMatchTheCodesInReplyJson()
    {
        JsonNode reply = JsonNode.Parse(File.ReadAllText(Path.Combine(ProtocolFiles.SchemasDirectory, "reply.json")))!;
        JsonArray options = reply["allOf"]![1]!["properties"]!["error"]!["properties"]!["code"]!["anyOf"]!.AsArray();
        IEnumerable<string> listed = options
            .Select(option => option!["const"]?.GetValue<string>())
            .OfType<string>();

        Assert.Equal(listed.Order(StringComparer.Ordinal), ErrorCodes.All.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void CloseCodesMatchTheContract()
    {
        Dictionary<string, int> listed = CloseCodeRowPattern().Matches(ProtocolFiles.ReadContract())
            .ToDictionary(match => match.Groups[2].Value, match => int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(4, listed.Count);
        Assert.Equal(CloseCodes.Unauthorized, listed["unauthorized"]);
        Assert.Equal(CloseCodes.Unpaired, listed["unpaired"]);
        Assert.Equal(CloseCodes.Replaced, listed["replaced"]);
        Assert.Equal(CloseCodes.HandshakeTimeout, listed["handshakeTimeout"]);
    }

    private static void AssertValid(string fixture, string json)
    {
        JsonSchema schema = ContractSchemas.For(ProtocolFiles.MessageName(fixture));
        EvaluationResults results = schema.Evaluate(JsonElement.Parse(json), Evaluation);

        IEnumerable<string> errors = (results.Details ?? [])
            .Where(detail => detail.Errors is not null)
            .SelectMany(detail => detail.Errors!.Select(error => $"{detail.InstanceLocation}: {error.Value}"));

        Assert.True(results.IsValid, $"{fixture}: {string.Join("; ", errors)}");
    }

    [GeneratedRegex(@"type: \{ const: (\w+) \}")]
    private static partial Regex TypeConstPattern();

    [GeneratedRegex(@"\| (\d{4}) \| `(\w+)` \|")]
    private static partial Regex CloseCodeRowPattern();
}
