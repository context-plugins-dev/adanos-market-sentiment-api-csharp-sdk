using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Daily activity breakdown for the selected period
/// </summary>
[JsonConverter(typeof(DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocksConverter))]
public record DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks
{
    private readonly Optional<IReadOnlyList<PolymarketDailyTrendItem>> _listOfPolymarketDailyTrendItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks(Optional<IReadOnlyList<PolymarketDailyTrendItem>> listOfPolymarketDailyTrendItemValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfPolymarketDailyTrendItemValue = listOfPolymarketDailyTrendItemValue;
        _unknownValue = unknownValue;
    }

    public static DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks ListOfPolymarketDailyTrendItem(IReadOnlyList<PolymarketDailyTrendItem> value) =>
        new(Optional<IReadOnlyList<PolymarketDailyTrendItem>>.Some(value), default);

    internal static DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfPolymarketDailyTrendItem([NotNullWhen(true)] out IReadOnlyList<PolymarketDailyTrendItem>? value) =>
        _listOfPolymarketDailyTrendItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<PolymarketDailyTrendItem>, TResult> onListOfPolymarketDailyTrendItem,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfPolymarketDailyTrendItem(
                out var listOfPolymarketDailyTrendItemValue) => onListOfPolymarketDailyTrendItem(
                listOfPolymarketDailyTrendItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<PolymarketDailyTrendItem>> onListOfPolymarketDailyTrendItem,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfPolymarketDailyTrendItem(
            out var listOfPolymarketDailyTrendItemValue)) onListOfPolymarketDailyTrendItem(
            listOfPolymarketDailyTrendItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks)} holds no value.");
    }

    public virtual bool Equals(DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfPolymarketDailyTrendItem(out var value) => other.TryGetListOfPolymarketDailyTrendItem(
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

        if (TryGetListOfPolymarketDailyTrendItem(out var listOfPolymarketDailyTrendItemValue))
        {
            hash.Add(0);
            hash.AddValue(listOfPolymarketDailyTrendItemValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocksConverter : JsonConverter<DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks>
{
    public override DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<PolymarketDailyTrendItem>>(
            root,
            options,
            out var listOfPolymarketDailyTrendItemValue))
        {
            return DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks.ListOfPolymarketDailyTrendItem(
                listOfPolymarketDailyTrendItemValue);
        }
        return DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfPolymarketDailyTrendItem(out var listOfPolymarketDailyTrendItemValue))
        {
            JsonSerializer.Serialize(writer, listOfPolymarketDailyTrendItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks)} contains no valid value to serialize.");
        }
    }
}
