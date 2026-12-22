using System.Text.Json.Serialization;

namespace IcueConnect.Protocol;

/// <summary>Why a request failed: the <c>error</c> object of a failed reply.</summary>
/// <param name="Code">A fixed code the phone can act on. Any string, so a code from a newer PC still reads.</param>
/// <param name="Message">Short text that explains the error in plain words.</param>
/// <param name="SupportedVersions">Only with unsupportedVersion: the values of v the PC supports. Left out of the JSON when null.</param>
public sealed record ReplyError(
    string Code,
    string Message,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<int>? SupportedVersions = null);
