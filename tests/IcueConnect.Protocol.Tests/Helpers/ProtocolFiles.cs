using System.Text.RegularExpressions;

namespace IcueConnect.Protocol.Tests.Helpers;

/// <summary>The contract, schemas and fixtures, copied next to the tests from <c>protocol/</c>.</summary>
internal static partial class ProtocolFiles
{
    public static string Root { get; } = Path.Combine(AppContext.BaseDirectory, "protocol");

    public static string SchemasDirectory { get; } = Path.Combine(Root, "schemas");

    public static string FixturesDirectory { get; } = Path.Combine(Root, "fixtures");

    /// <summary>Every fixture file name, such as <c>pairRequest.json</c> and <c>reply.error.json</c>.</summary>
    public static TheoryData<string> Fixtures
    {
        get
        {
            TheoryData<string> data = [];
            foreach (string file in Directory.GetFiles(FixturesDirectory, "*.json").Order(StringComparer.Ordinal))
            {
                data.Add(Path.GetFileName(file));
            }

            return data;
        }
    }

    public static string ReadFixture(string fileName)
    {
        return File.ReadAllText(Path.Combine(FixturesDirectory, fileName));
    }

    public static string ReadContract()
    {
        return File.ReadAllText(Path.Combine(Root, "asyncapi.yaml"));
    }

    /// <summary>The AsyncAPI message a fixture shows: the part of its name before the first dot.</summary>
    public static string MessageName(string fixtureFileName)
    {
        return fixtureFileName.Split('.')[0];
    }

    /// <summary>true for <c>reply</c> and the <c>&lt;type&gt;Reply</c> messages.</summary>
    public static bool IsReply(string messageName)
    {
        return messageName == ReplyMessage.MessageType || messageName.EndsWith("Reply", StringComparison.Ordinal);
    }

    /// <summary>The request a reply message answers: pair for pairReply, empty for the plain reply.</summary>
    public static string RequestTypeOf(string replyMessageName)
    {
        return replyMessageName == ReplyMessage.MessageType ? string.Empty : replyMessageName[..^"Reply".Length];
    }

    /// <summary>The names of every message in <c>asyncapi.yaml</c> (each message's <c>name:</c>).</summary>
    public static IReadOnlyList<string> ContractMessageNames()
    {
        return [.. MessageNamePattern().Matches(ReadContract()).Select(match => match.Groups[1].Value)];
    }

    [GeneratedRegex(@"^\s+name: (\w+)", RegexOptions.Multiline)]
    private static partial Regex MessageNamePattern();
}
