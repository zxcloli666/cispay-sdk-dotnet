using System.Text.Json;
using System.Text.Json.Serialization;
using CisPay.Sdk.Compatibility;

namespace CisPay.Sdk.Serialization;

public sealed class CisPayEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    private readonly Dictionary<TEnum, string> _toWire;
    private readonly Dictionary<string, TEnum> _fromWire;

    public CisPayEnumConverter(IReadOnlyDictionary<TEnum, string> mapping)
    {
        Guard.NotNull(mapping);

        _toWire = new Dictionary<TEnum, string>(mapping.Count);
        _fromWire = new Dictionary<string, TEnum>(mapping.Count, StringComparer.OrdinalIgnoreCase);

        foreach (var pair in mapping)
        {
            _toWire[pair.Key] = pair.Value;
            _fromWire[pair.Value] = pair.Key;
        }
    }

    public override TEnum Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException($"Expected string token for {typeof(TEnum).Name}, got {reader.TokenType}.");
        }

        var rawValue = reader.GetString();
        if (rawValue is not null && _fromWire.TryGetValue(rawValue, out var enumValue))
        {
            return enumValue;
        }

        throw new JsonException($"Unknown {typeof(TEnum).Name} value '{rawValue}'.");
    }

    public override void Write(
        Utf8JsonWriter writer,
        TEnum value,
        JsonSerializerOptions options)
    {
        if (!_toWire.TryGetValue(value, out var wireValue))
        {
            throw new JsonException($"Unsupported {typeof(TEnum).Name} value '{value}'.");
        }

        writer.WriteStringValue(wireValue);
    }
}
