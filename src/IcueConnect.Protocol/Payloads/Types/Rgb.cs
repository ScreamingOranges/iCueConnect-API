using System.Text.Json.Serialization;

using IcueConnect.Protocol.Converters;

namespace IcueConnect.Protocol.Payloads.Types;

/// <summary>A color. Written in JSON as <c>[r, g, b]</c>, each 0 to 255.</summary>
[JsonConverter(typeof(RgbJsonConverter))]
public readonly record struct Rgb(byte R, byte G, byte B);
