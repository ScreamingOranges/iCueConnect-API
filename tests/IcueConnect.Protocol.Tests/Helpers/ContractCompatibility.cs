using System.Globalization;
using System.Text.Json.Nodes;

namespace IcueConnect.Protocol.Tests.Helpers;

/// <summary>
/// Finds breaking changes between two bundled contracts (<c>asyncapi bundle</c> output).
/// Either app may be the newer one, so a change breaks if it breaks either direction: tightening
/// a rule breaks older senders, loosening it breaks older readers. So any change to what a
/// message accepts is breaking, except what the contract allows in a minor version: adding a
/// message, adding an optional field, and adding an error code next to the catch-all. A removed
/// message or operation, or an operation that changed direction, is breaking too.
/// <c>asyncapi diff</c> leaves payload changes unclassified, so it cannot catch any of this.
/// </summary>
internal static class ContractCompatibility
{
    // Words for readers only; changing them is never breaking.
    private static readonly HashSet<string> Annotations =
        ["description", "title", "$comment", "examples", "default", "$schema", "$id", "deprecated", "readOnly", "writeOnly"];

    // Keywords compared one by one below. Any other keyword that changes is breaking.
    private static readonly HashSet<string> Structural = ["properties", "required", "items", "then", "else", "allOf", "anyOf"];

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
            if (!JsonNode.DeepEquals(baseSchema, headSchema))
            {
                changes.Add($"{path}: changed");
            }

            return;
        }

        // Limits, type, const, enum, pattern and the like: any change breaks one direction.
        IEnumerable<string> keywords = before.Select(entry => entry.Key).Union(after.Select(entry => entry.Key));
        foreach (string keyword in keywords.Where(k => !Annotations.Contains(k) && !Structural.Contains(k) && !k.StartsWith("x-", StringComparison.Ordinal)))
        {
            if (!JsonNode.DeepEquals(before[keyword], after[keyword]))
            {
                changes.Add($"{path}/{keyword}: changed");
            }
        }

        // A field that becomes required breaks older senders; one that stops being required
        // breaks older readers.
        HashSet<string> wasRequired = [.. Strings(before["required"])];
        HashSet<string> isRequired = [.. Strings(after["required"])];
        if (!wasRequired.SetEquals(isRequired))
        {
            changes.Add($"{path}/required: changed");
        }

        // Removing or renaming a field is breaking; adding an optional one is not.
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
        CompareAllOf(before["allOf"], after["allOf"], $"{path}/allOf", changes);
        CompareAnyOf(before["anyOf"], after["anyOf"], $"{path}/anyOf", changes);
    }

    private static void CompareAllOf(JsonNode? baseAllOf, JsonNode? headAllOf, string path, List<string> changes)
    {
        JsonArray before = baseAllOf as JsonArray ?? [];
        JsonArray after = headAllOf as JsonArray ?? [];
        if (before.Count != after.Count)
        {
            changes.Add($"{path}: schemas added or removed");
            return;
        }

        for (int i = 0; i < before.Count; i++)
        {
            CompareSchema(before[i], after[i], $"{path}/{i}", changes);
        }
    }

    /// <summary>
    /// Options may change only as reply.json's error codes do: const options added or removed
    /// next to a catch-all option that both versions share, so what is accepted stays the same.
    /// </summary>
    private static void CompareAnyOf(JsonNode? baseAnyOf, JsonNode? headAnyOf, string path, List<string> changes)
    {
        List<JsonNode> before = Options(baseAnyOf);
        List<JsonNode> after = Options(headAnyOf);

        List<JsonNode> removed = [.. before.Where(option => !after.Any(o => JsonNode.DeepEquals(o, option)))];
        List<JsonNode> added = [.. after.Where(option => !before.Any(o => JsonNode.DeepEquals(o, option)))];
        if (removed.Count == 0 && added.Count == 0)
        {
            return;
        }

        bool sharedCatchAll = before.Any(option => IsCatchAll(option) && after.Any(o => JsonNode.DeepEquals(o, option)));
        bool onlyConstOptions = removed.Concat(added).All(IsConstOnly);
        if (!sharedCatchAll || !onlyConstOptions)
        {
            changes.Add($"{path}: options changed");
        }
    }

    // Options without their annotations, so a reworded description is not a change.
    private static List<JsonNode> Options(JsonNode? anyOf)
    {
        return anyOf is JsonArray array ? [.. array.OfType<JsonNode>().Select(WithoutAnnotations)] : [];
    }

    private static JsonNode WithoutAnnotations(JsonNode option)
    {
        JsonNode copy = option.DeepClone();
        if (copy is JsonObject schema)
        {
            foreach (string annotation in Annotations)
            {
                schema.Remove(annotation);
            }
        }

        return copy;
    }

    private static bool IsCatchAll(JsonNode option)
    {
        return option is JsonObject schema && !schema.ContainsKey("const") && !schema.ContainsKey("enum");
    }

    private static bool IsConstOnly(JsonNode option)
    {
        return option is JsonObject schema && schema.Count == 1 && schema.ContainsKey("const");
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

    private static IEnumerable<string> Strings(JsonNode? node)
    {
        return node is JsonArray array ? array.Select(item => item?.GetValue<string>()).OfType<string>() : [];
    }
}
