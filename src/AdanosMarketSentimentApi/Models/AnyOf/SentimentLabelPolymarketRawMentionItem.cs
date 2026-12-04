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
[JsonConverter(typeof(SentimentLabelPolymarketRawMentionItemConverter))]
public record SentimentLabelPolymarketRawMentionItem
{
    private readonly Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SentimentLabelPolymarketRawMentionItem(Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue,
        Optional<UnknownArm> unknownValue)
    {
        _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue =
            sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue;
        _unknownValue = unknownValue;
    }

    public static SentimentLabelPolymarketRawMentionItem SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks value) =>
        new(Optional<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>.Some(value), default);

    internal static SentimentLabelPolymarketRawMentionItem Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks([NotNullWhen(true)] out SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks? value) =>
        _sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SentimentLabelPolymarketRawMentionItem(SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks value) =>
        SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(value);

    public TResult Match<TResult>(Func<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks, TResult> onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue) => onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(SentimentLabelPolymarketRawMentionItem)} holds no value.")
        };

    public void Match(Action<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks> onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks,
        Action<JsonElement> otherwise)
    {
        if (TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue)) onSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SentimentLabelPolymarketRawMentionItem)} holds no value.");
    }

    public virtual bool Equals(SentimentLabelPolymarketRawMentionItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                out var value) => other.TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                    out var otherValue)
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

        if (TryGetSentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue))
        {
            hash.Add(0);
            hash.AddValue(sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SentimentLabelPolymarketRawMentionItemConverter : JsonConverter<SentimentLabelPolymarketRawMentionItem>
{
    public override SentimentLabelPolymarketRawMentionItem Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>(
            root,
            options,
            out var sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue))
        {
            return SentimentLabelPolymarketRawMentionItem.SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(
                sentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocksValue);
        }
        return SentimentLabelPolymarketRawMentionItem.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        SentimentLabelPolymarketRawMentionItem value,
        JsonSerializerOptions options)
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
            throw new JsonException(
                $"{nameof(SentimentLabelPolymarketRawMentionItem)} contains no valid value to serialize.");
        }
    }
}
