using Json.Schema;

namespace IcueConnect.Protocol.Tests.Helpers;

/// <summary>
/// The schema of each whole message, built the way <c>asyncapi.yaml</c> builds it: the envelope
/// (or reply.json) with <c>type</c> fixed, and the payload schema from <c>schemas/payloads/</c>.
/// </summary>
internal static class ContractSchemas
{
    private static readonly BuildOptions Options = LoadSchemas();

    public static JsonSchema For(string messageName)
    {
        if (messageName == ReplyMessage.MessageType)
        {
            return Build($$"""{ "$ref": "{{Uri("reply.json")}}" }""");
        }

        if (messageName.EndsWith("Reply", StringComparison.Ordinal))
        {
            string payload = Uri($"payloads/replies/{ProtocolFiles.RequestTypeOf(messageName)}.json");
            return Build($$"""
                { "allOf": [
                    { "$ref": "{{Uri("reply.json")}}" },
                    { "if": { "properties": { "ok": { "const": true } } },
                      "then": { "properties": { "payload": { "$ref": "{{payload}}" } } } } ] }
                """);
        }

        (string folder, string type) = messageName.EndsWith("Request", StringComparison.Ordinal)
            ? ("requests", messageName[..^"Request".Length])
            : ("events", messageName[..^"Event".Length]);

        return Build($$"""
            { "allOf": [
                { "$ref": "{{Uri("envelope.json")}}" },
                { "properties": {
                    "type": { "const": "{{type}}" },
                    "payload": { "$ref": "{{Uri($"payloads/{folder}/{type}.json")}}" } } } ] }
            """);
    }

    private static BuildOptions LoadSchemas()
    {
        BuildOptions options = new() { SchemaRegistry = new SchemaRegistry() };
        foreach (string file in Directory.GetFiles(ProtocolFiles.SchemasDirectory, "*.json", SearchOption.AllDirectories))
        {
            JsonSchema.FromFile(file, options);
        }

        return options;
    }

    private static string Uri(string relativePath)
    {
        return new Uri(Path.Combine(ProtocolFiles.SchemasDirectory, relativePath)).AbsoluteUri;
    }

    private static JsonSchema Build(string schemaJson)
    {
        return JsonSchema.FromText(schemaJson, Options);
    }
}
