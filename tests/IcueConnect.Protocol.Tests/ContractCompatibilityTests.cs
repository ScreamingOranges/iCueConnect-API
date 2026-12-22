using System.Text.Json.Nodes;

namespace IcueConnect.Protocol.Tests;

public sealed class ContractCompatibilityTests
{
    private const string BaseContract = """
        {
          "info": { "version": "1.0.0" },
          "components": { "messages": {
            "setColorRequest": { "payload": { "allOf": [
              { "type": "object", "required": ["v"], "properties": { "v": { "type": "integer" } } },
              { "properties": {
                "type": { "const": "setColor" },
                "payload": {
                  "type": "object",
                  "required": ["target"],
                  "properties": {
                    "target": { "type": "string", "description": "A device id." },
                    "durationMs": { "type": "integer", "minimum": 100, "maximum": 10000 } } } } } ] } } } },
          "operations": { "setColor": { "action": "receive" } }
        }
        """;

    /// <summary>
    /// Run by the breaking-change step in CI, which bundles the base branch's contract and this
    /// one and passes their paths. Skipped everywhere else.
    /// </summary>
    [Fact]
    public void ThisChangeDoesNotBreakTheBaseContract()
    {
        string? basePath = Environment.GetEnvironmentVariable("CONTRACT_BASE_BUNDLE");
        string? headPath = Environment.GetEnvironmentVariable("CONTRACT_HEAD_BUNDLE");
        Assert.SkipWhen(basePath is null || headPath is null, "Runs only in the CI breaking-change step.");

        JsonNode before = JsonNode.Parse(File.ReadAllText(basePath!))!;
        JsonNode after = JsonNode.Parse(File.ReadAllText(headPath!))!;
        IReadOnlyList<string> changes = ContractCompatibility.BreakingChanges(before, after);

        Assert.True(
            changes.Count == 0 || ContractCompatibility.MajorVersion(after) > ContractCompatibility.MajorVersion(before),
            "Breaking changes need a new major version (info.version and v):\n" + string.Join("\n", changes));
    }

    [Fact]
    public void RenamedFieldIsBreaking()
    {
        Assert.Contains(Changes(c => Payload(c)["properties"]!.AsObject().Remove("target")), change => change.Contains("target: field removed", StringComparison.Ordinal));
    }

    [Fact]
    public void NewlyRequiredFieldIsBreaking()
    {
        Assert.NotEmpty(Changes(c => Payload(c)["required"]!.AsArray().Add("durationMs")));
    }

    [Fact]
    public void TighterLimitIsBreaking()
    {
        Assert.NotEmpty(Changes(c => Payload(c)["properties"]!["durationMs"]!["maximum"] = 5000));
    }

    [Fact]
    public void ChangedTypeNameIsBreaking()
    {
        Assert.NotEmpty(Changes(c => c["components"]!["messages"]!["setColorRequest"]!["payload"]!["allOf"]![1]!["properties"]!["type"]!["const"] = "setColour"));
    }

    [Fact]
    public void RemovedMessageIsBreaking()
    {
        Assert.NotEmpty(Changes(c => c["components"]!["messages"]!.AsObject().Remove("setColorRequest")));
    }

    [Fact]
    public void AddedOptionalFieldLooserLimitAndNewDescriptionAreNotBreaking()
    {
        Assert.Empty(Changes(c =>
        {
            JsonObject payload = Payload(c);
            payload["properties"]!["brightness"] = new JsonObject { ["type"] = "integer" };
            payload["properties"]!["durationMs"]!["maximum"] = 20000;
            payload["properties"]!["target"]!["description"] = "The device's iCUE id.";
        }));
    }

    private static IReadOnlyList<string> Changes(Action<JsonNode> change)
    {
        JsonNode before = JsonNode.Parse(BaseContract)!;
        JsonNode after = JsonNode.Parse(BaseContract)!;
        change(after);

        return ContractCompatibility.BreakingChanges(before, after);
    }

    private static JsonObject Payload(JsonNode contract)
    {
        return contract["components"]!["messages"]!["setColorRequest"]!["payload"]!["allOf"]![1]!["properties"]!["payload"]!.AsObject();
    }
}