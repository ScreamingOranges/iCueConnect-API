namespace IcueConnect.Protocol;

/// <summary>Checks text written as base64url without padding.</summary>
internal static class Base64UrlText
{
    /// <summary>Returns <paramref name="value"/> when it is base64url text of exactly <paramref name="length"/> characters.</summary>
    /// <exception cref="ArgumentException">The value has another length or a character outside A-Z, a-z, 0-9, - and _.</exception>
    public static string Require(string value, int length, string paramName)
    {
        ArgumentNullException.ThrowIfNull(value, paramName);

        if (value.Length != length || !value.All(IsBase64UrlChar))
        {
            throw new ArgumentException($"Must be {length} base64url characters (A-Z, a-z, 0-9, - and _).", paramName);
        }

        return value;
    }

    private static bool IsBase64UrlChar(char c)
    {
        return char.IsAsciiLetterOrDigit(c) || c is '-' or '_';
    }
}
