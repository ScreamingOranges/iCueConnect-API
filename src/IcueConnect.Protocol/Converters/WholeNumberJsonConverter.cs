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
        if (reader.TokenType == JsonTokenType.Number && WholeNumber.TryRead(ref reader, out int value))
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
}
