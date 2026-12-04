using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today). Null when no qualifying news data exists.
/// </summary>
[JsonConverter(typeof(TrendNewsCompareStockItemConverter))]
public record TrendNewsCompareStockItem
{
    private readonly Optional<Trend> _trendValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TrendNewsCompareStockItem(Optional<Trend> trendValue, Optional<UnknownArm> unknownValue)
    {
        _trendValue = trendValue;
        _unknownValue = unknownValue;
    }

    public static TrendNewsCompareStockItem Trend(Trend value) => new(Optional<Trend>.Some(value), default);

    internal static TrendNewsCompareStockItem Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTrend([NotNullWhen(true)] out Trend? value) => _trendValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TrendNewsCompareStockItem(Trend value) => Trend(value);

    public TResult Match<TResult>(Func<Trend, TResult> onTrend, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTrend(out var trendValue) => onTrend(trendValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TrendNewsCompareStockItem)} holds no value.")
        };

    public void Match(Action<Trend> onTrend, Action<JsonElement> otherwise)
    {
        if (TryGetTrend(out var trendValue)) onTrend(trendValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TrendNewsCompareStockItem)} holds no value.");
    }

    public virtual bool Equals(TrendNewsCompareStockItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetTrend(out var value) => other.TryGetTrend(out var otherValue)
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

        if (TryGetTrend(out var trendValue))
        {
            hash.Add(0);
            hash.AddValue(trendValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TrendNewsCompareStockItemConverter : JsonConverter<TrendNewsCompareStockItem>
{
    public override TrendNewsCompareStockItem Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Trend>(root, options, out var trendValue))
        {
            return TrendNewsCompareStockItem.Trend(trendValue);
        }
        return TrendNewsCompareStockItem.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TrendNewsCompareStockItem value, JsonSerializerOptions options)
    {
        if (value.TryGetTrend(out var trendValue))
        {
            JsonSerializer.Serialize(writer, trendValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TrendNewsCompareStockItem)} contains no valid value to serialize.");
        }
    }
}
