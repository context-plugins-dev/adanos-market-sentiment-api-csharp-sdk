using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Deprecated. Outcome-aware bearish market count retained for v1 compatibility; prefer bearish_pct with trade_count and market_count for public analysis.
/// </summary>
[JsonConverter(typeof(NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocksConverter))]
public record NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks
{
    private readonly Optional<int> _intValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks(Optional<int> intValue,
        Optional<UnknownArm> unknownValue)
    {
        _intValue = intValue;
        _unknownValue = unknownValue;
    }

    public static NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks Int(int value) =>
        new(Optional<int>.Some(value), default);

    internal static NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInt(out int value) => _intValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks(int value) =>
        Int(value);

    public TResult Match<TResult>(Func<int, TResult> onInt, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInt(out var intValue) => onInt(intValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.")
        };

    public void Match(Action<int> onInt, Action<JsonElement> otherwise)
    {
        if (TryGetInt(out var intValue)) onInt(intValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.");
    }

    public virtual bool Equals(NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInt(out var value) => other.TryGetInt(out var otherValue)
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

        if (TryGetInt(out var intValue))
        {
            hash.Add(0);
            hash.AddValue(intValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocksConverter : JsonConverter<NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks>
{
    public override NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Number)
        {
            if (root.TryGetInt32(out var intValue) && intValue.MeetsMinimum(0))
            {
                return NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks.Int(intValue);
            }
        }
        return NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks value,
        JsonSerializerOptions options)
    {
        if (value.TryGetInt(out var intValue))
        {
            JsonSerializer.Serialize(writer, intValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks)} contains no valid value to serialize.");
        }
    }
}
