using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top markets with an active/open snapshot during the retained snapshot portion of the selected UTC-day period for this ticker (including the current UTC day so far), capped at 10 and sorted as representative sentiment evidence: outcome-aware directional markets first, opposing signals kept visible when present, then trade count, with non-open markets de-prioritized and 24h volume and liquidity as tie-breakers. For windows longer than raw snapshot retention, ticker analytics still use daily aggregates, while this list is limited to retained market snapshots. Item prices and liquidity come from the selected in-period snapshot, not necessarily the current market state. <c>active</c> indicates whether the market is currently open, so historical in-period evidence can now have a non-open current state. <c>market_status</c> gives the compact current state.
/// </summary>
[JsonConverter(typeof(TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocksConverter))]
public record TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks
{
    private readonly Optional<IReadOnlyList<PolymarketTopMention>> _listOfPolymarketTopMentionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks(Optional<IReadOnlyList<PolymarketTopMention>> listOfPolymarketTopMentionValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPolymarketTopMentionValue = listOfPolymarketTopMentionValue;
        _unknownValue = unknownValue;
    }

    public static TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks ListOfPolymarketTopMention(IReadOnlyList<PolymarketTopMention> value) =>
        new(Optional<IReadOnlyList<PolymarketTopMention>>.Some(value), default);

    internal static TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPolymarketTopMention([NotNullWhen(true)] out IReadOnlyList<PolymarketTopMention>? value) =>
        _listOfPolymarketTopMentionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PolymarketTopMention>, TResult> onListOfPolymarketTopMention,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPolymarketTopMention(
                out var listOfPolymarketTopMentionValue) => onListOfPolymarketTopMention(
                listOfPolymarketTopMentionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PolymarketTopMention>> onListOfPolymarketTopMention,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfPolymarketTopMention(out var listOfPolymarketTopMentionValue)) onListOfPolymarketTopMention(
            listOfPolymarketTopMentionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.");
    }

    public virtual bool Equals(TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPolymarketTopMention(out var value) => other.TryGetListOfPolymarketTopMention(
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

        if (TryGetListOfPolymarketTopMention(out var listOfPolymarketTopMentionValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPolymarketTopMentionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocksConverter : JsonConverter<TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks>
{
    public override TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PolymarketTopMention>>(
            root,
            options,
            out var listOfPolymarketTopMentionValue))
        {
            return TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks.ListOfPolymarketTopMention(
                listOfPolymarketTopMentionValue);
        }
        return TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfPolymarketTopMention(out var listOfPolymarketTopMentionValue))
        {
            JsonSerializer.Serialize(writer, listOfPolymarketTopMentionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks)} contains no valid value to serialize.");
        }
    }
}
