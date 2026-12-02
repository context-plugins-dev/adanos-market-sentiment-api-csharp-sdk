using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Filter by asset type. Omit or use 'all' for all assets.
/// </summary>
[JsonConverter(typeof(Type11Converter))]
public record Type11
{
    private readonly Optional<TypeEnum> _typeEnumValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Type11(Optional<TypeEnum> typeEnumValue, Optional<UnknownArm> unknownValue)
    {
        _typeEnumValue = typeEnumValue;
        _unknownValue = unknownValue;
    }

    public static Type11 TypeEnum(TypeEnum value) => new(Optional<TypeEnum>.Some(value), default);

    internal static Type11 Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTypeEnum([NotNullWhen(true)] out TypeEnum? value) => _typeEnumValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Type11(TypeEnum value) => TypeEnum(value);

    public TResult Match<TResult>(Func<TypeEnum, TResult> onTypeEnum, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTypeEnum(out var typeEnumValue) => onTypeEnum(typeEnumValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Type11)} holds no value.")
        };

    public void Match(Action<TypeEnum> onTypeEnum, Action<JsonElement> otherwise)
    {
        if (TryGetTypeEnum(out var typeEnumValue)) onTypeEnum(typeEnumValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Type11)} holds no value.");
    }
}

file sealed class Type11Converter : JsonConverter<Type11>
{
    public override Type11 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TypeEnum>(root, options, out var typeEnumValue))
        {
            return Type11.TypeEnum(typeEnumValue);
        }
        return Type11.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Type11 value, JsonSerializerOptions options)
    {
        if (value.TryGetTypeEnum(out var typeEnumValue))
        {
            JsonSerializer.Serialize(writer, typeEnumValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Type11)} contains no valid value to serialize.");
        }
    }
}
