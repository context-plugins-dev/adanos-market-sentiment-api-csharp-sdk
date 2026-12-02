using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Classification derived from <c>sentiment_score</c>: positive=bullish, negative=bearish, neutral=flat; null when <c>sentiment_score</c> is null
/// </summary>
[JsonConverter(typeof(SentimentLabel1Converter))]
public record SentimentLabel1
{
    private readonly Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SentimentLabel1(Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue,
        Optional<UnknownArm> unknownValue)
    {
        _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue =
            sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue;
        _unknownValue = unknownValue;
    }

    public static SentimentLabel1 SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks value) =>
        new(Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>.Some(value), default);

    internal static SentimentLabel1 Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks([NotNullWhen(true)] out SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks? value) =>
        _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SentimentLabel1(SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks value) =>
        SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(value);

    public TResult Match<TResult>(Func<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks, TResult> onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue) => onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SentimentLabel1)} holds no value.")
        };

    public void Match(Action<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks,
        Action<JsonElement> otherwise)
    {
        if (TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue)) onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SentimentLabel1)} holds no value.");
    }
}

file sealed class SentimentLabel1Converter : JsonConverter<SentimentLabel1>
{
    public override SentimentLabel1 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>(
            root,
            options,
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue))
        {
            return SentimentLabel1.SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue);
        }
        return SentimentLabel1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, SentimentLabel1 value, JsonSerializerOptions options)
    {
        if (value.TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue))
        {
            JsonSerializer.Serialize(
                writer,
                sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue,
                options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(SentimentLabel1)} contains no valid value to serialize.");
        }
    }
}
