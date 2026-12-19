using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Beauo.Types.Primitives;

namespace Beauo.Services.Serialization;

public sealed class SmartEnumJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) => FindSmartEnumRoot(typeToConvert) is not null;

    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        Type enumRoot = FindSmartEnumRoot(typeToConvert)!;
        Type converterType = typeof(SmartEnumJsonConverter<>).MakeGenericType(enumRoot);
        return (JsonConverter)Activator.CreateInstance(converterType)!;
    }

    private static Type? FindSmartEnumRoot(Type type)
    {
        Type? current = type;
        while (current is not null && current != typeof(object))
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(SmartEnum<>))
            {
                return current.GetGenericArguments()[0];
            }

            current = current.BaseType;
        }

        return null;
    }

    private sealed class SmartEnumJsonConverter<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicFields)] TEnum>
        : JsonConverter<TEnum>
        where TEnum : SmartEnum<TEnum>
    {
        public override bool CanConvert(Type typeToConvert)
            => typeof(TEnum).IsAssignableFrom(typeToConvert);

        public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String)
            {
                throw new JsonException($"Expected string code for {typeof(TEnum).Name}.");
            }

            string? code = reader.GetString();
            return SmartEnum<TEnum>.TryFromCode(code, out TEnum? value)
                ? value
                : throw new JsonException($"Unknown {typeof(TEnum).Name} code '{code}'.");
        }

        public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.Code);
    }
}