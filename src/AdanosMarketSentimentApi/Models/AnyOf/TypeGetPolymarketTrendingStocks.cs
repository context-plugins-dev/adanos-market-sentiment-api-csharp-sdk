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
[JsonConverter(typeof(TypeGetPolymarketTrendingStocksConverter))]
public record TypeGetPolymarketTrendingStocks
{
    private readonly Optional<TypeEnum> _typeEnumValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TypeGetPolymarketTrendingStocks(Optional<TypeEnum> typeEnumValue, Optional<UnknownArm> unknownValue)
    {
        _typeEnumValue = typeEnumValue;
        _unknownValue = unknownValue;
    }

    public static TypeGetPolymarketTrendingStocks TypeEnum(TypeEnum value) =>
        new(Optional<TypeEnum>.Some(value), default);

    internal static TypeGetPolymarketTrendingStocks Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTypeEnum([NotNullWhen(true)] out TypeEnum? value) => _typeEnumValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TypeGetPolymarketTrendingStocks(TypeEnum value) => TypeEnum(value);

    public TResult Match<TResult>(Func<TypeEnum, TResult> onTypeEnum, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTypeEnum(out var typeEnumValue) => onTypeEnum(typeEnumValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TypeGetPolymarketTrendingStocks)} holds no value.")
        };

    public void Match(Action<TypeEnum> onTypeEnum, Action<JsonElement> otherwise)
    {
        if (TryGetTypeEnum(out var typeEnumValue)) onTypeEnum(typeEnumValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TypeGetPolymarketTrendingStocks)} holds no value.");
    }

    public virtual bool Equals(TypeGetPolymarketTrendingStocks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTypeEnum(out var value) => other.TryGetTypeEnum(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetTypeEnum(out var typeEnumValue))
        {
            hash.Add(0);
            hash.AddValue(typeEnumValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TypeGetPolymarketTrendingStocksConverter : JsonConverter<TypeGetPolymarketTrendingStocks>
{
    public override TypeGetPolymarketTrendingStocks Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<TypeEnum>(root, options, out var typeEnumValue))
        {
            return TypeGetPolymarketTrendingStocks.TypeEnum(typeEnumValue);
        }
        return TypeGetPolymarketTrendingStocks.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TypeGetPolymarketTrendingStocks value,
        JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(TypeGetPolymarketTrendingStocks)} contains no valid value to serialize.");
        }
    }
}
