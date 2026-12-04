using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. Null when the selected window has no measurable Polymarket heat. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
/// </summary>
[JsonConverter(typeof(TrendPolymarketMarketSentimentResponseConverter))]
public record TrendPolymarketMarketSentimentResponse
{
    private readonly Optional<Trend> _trendValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TrendPolymarketMarketSentimentResponse(Optional<Trend> trendValue, Optional<UnknownArm> unknownValue)
    {
        _trendValue = trendValue;
        _unknownValue = unknownValue;
    }

    public static TrendPolymarketMarketSentimentResponse Trend(Trend value) =>
        new(Optional<Trend>.Some(value), default);

    internal static TrendPolymarketMarketSentimentResponse Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTrend([NotNullWhen(true)] out Trend? value) => _trendValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator TrendPolymarketMarketSentimentResponse(Trend value) => Trend(value);

    public TResult Match<TResult>(Func<Trend, TResult> onTrend, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTrend(out var trendValue) => onTrend(trendValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TrendPolymarketMarketSentimentResponse)} holds no value.")
        };

    public void Match(Action<Trend> onTrend, Action<JsonElement> otherwise)
    {
        if (TryGetTrend(out var trendValue)) onTrend(trendValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TrendPolymarketMarketSentimentResponse)} holds no value.");
    }

    public virtual bool Equals(TrendPolymarketMarketSentimentResponse? other)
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

file sealed class TrendPolymarketMarketSentimentResponseConverter : JsonConverter<TrendPolymarketMarketSentimentResponse>
{
    public override TrendPolymarketMarketSentimentResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Trend>(root, options, out var trendValue))
        {
            return TrendPolymarketMarketSentimentResponse.Trend(trendValue);
        }
        return TrendPolymarketMarketSentimentResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TrendPolymarketMarketSentimentResponse value,
        JsonSerializerOptions options)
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
            throw new JsonException(
                $"{nameof(TrendPolymarketMarketSentimentResponse)} contains no valid value to serialize.");
        }
    }
}
