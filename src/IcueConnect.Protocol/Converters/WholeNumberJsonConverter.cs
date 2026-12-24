using System.Text.Json;
using System.Text.Json.Serialization;

namespace IcueConnect.Protocol.Converters;

/// <summary>
/// Reads an <see cref="int"/> written as any whole number, including with a zero fraction such
/// as <c>2000.0</c> or <c>1e3</c>, which JSON Schema's <c>integer</c> allows. Writes it without one.
/// </summary>
public sealed class WholeNumberJsonConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number && TryRead(ref reader, out int value))
        {
            return value;
        }

        throw new JsonException("Expected a whole number.");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteNumberValue(value);
    }

    /// <summary>Reads the reader's current number token as a whole number.</summary>
    internal static bool TryRead(ref Utf8JsonReader reader, out int value)
    {
        if (reader.TryGetInt32(out value))
        {
            return true;
        }

        return reader.TryGetDouble(out double number) && TryConvert(number, out value);
    }

    /// <summary>Reads a JSON number element as a whole number.</summary>
    internal static bool TryGet(JsonElement element, out int value)
    {
        value = 0;
        if (element.ValueKind != JsonValueKind.Number)
        {
            return false;
        }

        if (element.TryGetInt32(out value))
        {
            return true;
        }

        return element.TryGetDouble(out double number) && TryConvert(number, out value);
    }

    private static bool TryConvert(double number, out int value)
    {
        bool whole = double.IsFinite(number) && Math.Floor(number) == number && number >= int.MinValue && number <= int.MaxValue;
        value = whole ? (int)number : 0;
        return whole;
    }
}
