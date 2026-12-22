using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace IcueConnect.Protocol.Tests;

/// <summary>
/// Finds changes between two bundled contracts (<c>asyncapi bundle</c> output) that would break
/// an app built against the older one: a removed message or operation, and inside message
/// payloads a removed or renamed field, a newly required field, a changed type or const, a
/// tighter limit or pattern. <c>asyncapi diff</c> leaves payload changes unclassified, so it
/// cannot catch these. Adding optional fields, messages and descriptions is not breaking.
/// </summary>
internal static class ContractCompatibility
{
    private static readonly string[] Raised = ["minimum", "exclusiveMinimum", "minItems", "minLength"];

    private static readonly string[] Lowered = ["maximum", "exclusiveMaximum", "maxItems", "maxLength"];

    public static IReadOnlyList<string> BreakingChanges(JsonNode baseContract, JsonNode headContract)
    {
        ArgumentNullException.ThrowIfNull(baseContract);
        ArgumentNullException.ThrowIfNull(headContract);

        List<string> changes = [];

        JsonObject baseMessages = Section(baseContract, "components", "messages");
        JsonObject headMessages = Section(headContract, "components", "messages");
        foreach ((string name, JsonNode? message) in baseMessages)
        {
            if (!headMessages.TryGetPropertyValue(name, out JsonNode? headMessage))
            {
                changes.Add($"/components/messages/{name}: message removed");
                continue;
            }

            CompareSchema(message?["payload"], headMessage?["payload"], $"/components/messages/{name}/payload", changes);
        }

        JsonObject baseOperations = Section(baseContract, "operations");
        JsonObject headOperations = Section(headContract, "operations");
        foreach ((string name, JsonNode? operation) in baseOperations)
        {
            if (!headOperations.TryGetPropertyValue(name, out JsonNode? headOperation))
            {
                changes.Add($"/operations/{name}: operation removed");
            }
            else if (!JsonNode.DeepEquals(operation?["action"], headOperation?["action"]))
            {
                changes.Add($"/operations/{name}/action: direction changed");
            }
        }

        return changes;
    }

    /// <summary>The major number of <c>info.version</c>, which every message's <c>v</c> equals.</summary>
    public static int MajorVersion(JsonNode contract)
    {
        ArgumentNullException.ThrowIfNull(contract);

        string version = contract["info"]?["version"]?.GetValue<string>() ?? "0";
        return int.Parse(version.Split('.')[0], CultureInfo.InvariantCulture);
    }

    private static void CompareSchema(JsonNode? baseSchema, JsonNode? headSchema, string path, List<string> changes)
    {
        if (baseSchema is not JsonObject before || headSchema is not JsonObject after)
        {
            return;
        }

        foreach (string keyword in (string[])["type", "const", "pattern"])
        {
            if (before.ContainsKey(keyword) || after.ContainsKey(keyword))
            {
                if (!JsonNode.DeepEquals(before[keyword], after[keyword]))
                {
                    changes.Add($"{path}/{keyword}: changed");
                }
            }
        }

        foreach (string keyword in Raised)
        {
            if (Number(after, keyword) is double now && (Number(before, keyword) is not double was || now > was))
            {
                changes.Add($"{path}/{keyword}: raised to {now}");
            }
        }

        foreach (string keyword in Lowered)
        {
            if (Number(after, keyword) is double now && (Number(before, keyword) is not double was || now < was))
            {
                changes.Add($"{path}/{keyword}: lowered to {now}");
            }
        }

        if (after["additionalProperties"] is JsonValue closed && closed.TryGetValue(out bool allowed) && !allowed)
        {
            changes.Add($"{path}/additionalProperties: set to false");
        }

        HashSet<string> wasRequired = [.. Strings(before["required"])];
        foreach (string field in Strings(after["required"]).Where(field => !wasRequired.Contains(field)))
        {
            changes.Add($"{path}/required: {field} is now required");
        }

        if (before["properties"] is JsonObject baseProperties)
        {
            JsonObject? headProperties = after["properties"] as JsonObject;
            foreach ((string name, JsonNode? property) in baseProperties)
            {
                if (headProperties is null || !headProperties.TryGetPropertyValue(name, out JsonNode? headProperty))
                {
                    changes.Add($"{path}/properties/{name}: field removed or renamed");
                    continue;
                }

                CompareSchema(property, headProperty, $"{path}/properties/{name}", changes);
            }
        }

        CompareSchema(before["items"], after["items"], $"{path}/items", changes);
        CompareSchema(before["then"], after["then"], $"{path}/then", changes);
        CompareSchema(before["else"], after["else"], $"{path}/else", changes);

        if (before["allOf"] is JsonArray baseAll)
        {
            JsonArray? headAll = after["allOf"] as JsonArray;
            for (int i = 0; i < baseAll.Count; i++)
            {
                if (headAll is null || i >= headAll.Count)
                {
                    changes.Add($"{path}/allOf/{i}: removed");
                    continue;
                }

                CompareSchema(baseAll[i], headAll[i], $"{path}/allOf/{i}", changes);
            }
        }
    }

    private static JsonObject Section(JsonNode contract, params string[] keys)
    {
        JsonNode? node = contract;
        foreach (string key in keys)
        {
            node = node?[key];
        }

        return node as JsonObject ?? [];
    }

    private static double? Number(JsonObject schema, string keyword)
    {
        return schema[keyword] is JsonValue value && value.GetValueKind() == JsonValueKind.Number
            ? double.Parse(value.ToJsonString(), CultureInfo.InvariantCulture)
            : null;
    }

    private static IEnumerable<string> Strings(JsonNode? node)
    {
        return node is JsonArray array ? array.Select(item => item?.GetValue<string>()).OfType<string>() : [];
    }
}