using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace TajamarConnect.Api.Serialization;

/// <summary>
/// Garantiza que System.Text.Json respete los atributos [EnumMember(Value = "...")]
/// generados por NSwag desde specs/openapi/api.yaml, sobrescribiendo el
/// [JsonConverter(typeof(JsonStringEnumConverter))] sin policy que emite NSwag.
/// </summary>
public static class EnumMemberJsonModifier
{
    public static void Apply(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        foreach (var property in typeInfo.Properties)
        {
            var underlyingType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            if (!underlyingType.IsEnum)
            {
                continue;
            }

            var converterType = typeof(EnumMemberJsonConverter<>).MakeGenericType(underlyingType);
            var converter = (JsonConverter)Activator.CreateInstance(converterType)!;

            property.CustomConverter = Nullable.GetUnderlyingType(property.PropertyType) is not null
                ? (JsonConverter)Activator.CreateInstance(
                    typeof(NullableEnumMemberJsonConverter<>).MakeGenericType(underlyingType),
                    converter)!
                : converter;
        }
    }

    private sealed class EnumMemberJsonConverter<TEnum> : JsonConverter<TEnum>
        where TEnum : struct, Enum
    {
        private readonly Dictionary<TEnum, string> _toString = new();
        private readonly Dictionary<string, TEnum> _fromString = new(StringComparer.OrdinalIgnoreCase);

        public EnumMemberJsonConverter()
        {
            foreach (var value in Enum.GetValues<TEnum>())
            {
                var name = Enum.GetName(value)!;
                var member = typeof(TEnum).GetField(name, BindingFlags.Public | BindingFlags.Static);
                var wireValue = member?.GetCustomAttribute<EnumMemberAttribute>()?.Value ?? name;
                _toString[value] = wireValue;
                _fromString[wireValue] = value;
                _fromString.TryAdd(name, value);
            }
        }

        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var raw = reader.GetString();
            if (raw is not null && _fromString.TryGetValue(raw, out var parsed))
            {
                return parsed;
            }

            throw new JsonException($"Invalid value '{raw}' for enum '{typeof(TEnum).Name}'.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(_toString.TryGetValue(value, out var wire) ? wire : value.ToString());
        }
    }

    private sealed class NullableEnumMemberJsonConverter<TEnum>(JsonConverter<TEnum> inner) : JsonConverter<TEnum?>
        where TEnum : struct, Enum
    {
        public override TEnum? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType == JsonTokenType.Null
                ? null
                : inner.Read(ref reader, typeof(TEnum), options);
        }

        public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
        {
            if (value is null)
            {
                writer.WriteNullValue();
                return;
            }

            inner.Write(writer, value.Value, options);
        }
    }
}
