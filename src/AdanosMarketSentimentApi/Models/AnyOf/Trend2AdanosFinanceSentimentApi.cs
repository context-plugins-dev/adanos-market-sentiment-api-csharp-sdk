using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
/// </summary>
[JsonConverter(typeof(Trend2AdanosFinanceSentimentApiConverter))]
public record Trend2AdanosFinanceSentimentApi
{
    private readonly Optional<Trend> _trendValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Trend2AdanosFinanceSentimentApi(Optional<Trend> trendValue, Optional<UnknownArm> unknownValue)
    {
        _trendValue = trendValue;
        _unknownValue = unknownValue;
    }

    public static Trend2AdanosFinanceSentimentApi Trend(Trend value) => new(Optional<Trend>.Some(value), default);

    internal static Trend2AdanosFinanceSentimentApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetTrend([NotNullWhen(true)] out Trend? value) => _trendValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Trend2AdanosFinanceSentimentApi(Trend value) => Trend(value);

    public TResult Match<TResult>(Func<Trend, TResult> onTrend, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTrend(out var trendValue) => onTrend(trendValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Trend2AdanosFinanceSentimentApi)} holds no value.")
        };

    public void Match(Action<Trend> onTrend, Action<JsonElement> otherwise)
    {
        if (TryGetTrend(out var trendValue)) onTrend(trendValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Trend2AdanosFinanceSentimentApi)} holds no value.");
    }
}

file sealed class Trend2AdanosFinanceSentimentApiConverter : JsonConverter<Trend2AdanosFinanceSentimentApi>
{
    public override Trend2AdanosFinanceSentimentApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Trend>(root, options, out var trendValue))
        {
            return Trend2AdanosFinanceSentimentApi.Trend(trendValue);
        }
        return Trend2AdanosFinanceSentimentApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Trend2AdanosFinanceSentimentApi value,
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
            throw new JsonException($"{nameof(Trend2AdanosFinanceSentimentApi)} contains no valid value to serialize.");
        }
    }
}
