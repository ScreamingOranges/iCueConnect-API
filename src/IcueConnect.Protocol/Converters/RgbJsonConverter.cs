using System.Text.Json;
using System.Text.Json.Serialization;

using IcueConnect.Protocol.Payloads.Types;

namespace IcueConnect.Protocol.Converters;

/// <summary>Reads and writes <see cref="Rgb"/> as a JSON array of three integers, each 0 to 255.</summary>
public sealed class RgbJsonConverter : JsonConverter<Rgb>
{
    public override Rgb Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("rgb must be an array of three integers.");
        }

        byte r = ReadChannel(ref reader);
        byte g = ReadChannel(ref reader);
        byte b = ReadChannel(ref reader);

        if (!reader.Read() || reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException("rgb must have exactly three values.");
        }

        return new Rgb(r, g, b);
    }

    public override void Write(Utf8JsonWriter writer, Rgb value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);

        writer.WriteStartArray();
        writer.WriteNumberValue(value.R);
        writer.WriteNumberValue(value.G);
        writer.WriteNumberValue(value.B);
        writer.WriteEndArray();
    }

    private static byte ReadChannel(ref Utf8JsonReader reader)
    {
        if (!reader.Read() || reader.TokenType == JsonTokenType.EndArray)
        {
            throw new JsonException("rgb must have exactly three values.");
        }

        if (reader.TokenType != JsonTokenType.Number
            || !WholeNumberJsonConverter.TryRead(ref reader, out int value)
            || value < byte.MinValue
            || value > byte.MaxValue)
        {
            throw new JsonException("Each rgb value must be an integer from 0 to 255.");
        }

        return (byte)value;
    }
}
