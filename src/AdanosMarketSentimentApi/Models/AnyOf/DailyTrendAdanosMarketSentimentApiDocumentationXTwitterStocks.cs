using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Daily mention breakdown for the selected period
/// </summary>
[JsonConverter(typeof(DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocksConverter))]
public record DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks
{
    private readonly Optional<IReadOnlyList<XDailyTrendItem>> _listOfXDailyTrendItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks(Optional<IReadOnlyList<XDailyTrendItem>> listOfXDailyTrendItemValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfXDailyTrendItemValue = listOfXDailyTrendItemValue;
        _unknownValue = unknownValue;
    }

    public static DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks ListOfXDailyTrendItem(IReadOnlyList<XDailyTrendItem> value) =>
        new(Optional<IReadOnlyList<XDailyTrendItem>>.Some(value), default);

    internal static DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfXDailyTrendItem([NotNullWhen(true)] out IReadOnlyList<XDailyTrendItem>? value) =>
        _listOfXDailyTrendItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<XDailyTrendItem>, TResult> onListOfXDailyTrendItem,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfXDailyTrendItem(out var listOfXDailyTrendItemValue) => onListOfXDailyTrendItem(
                listOfXDailyTrendItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<XDailyTrendItem>> onListOfXDailyTrendItem, Action<JsonElement> otherwise)
    {
        if (TryGetListOfXDailyTrendItem(out var listOfXDailyTrendItemValue)) onListOfXDailyTrendItem(
            listOfXDailyTrendItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks)} holds no value.");
    }
}

file sealed class DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocksConverter : JsonConverter<DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks>
{
    public override DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<XDailyTrendItem>>(
            root,
            options,
            out var listOfXDailyTrendItemValue))
        {
            return DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks.ListOfXDailyTrendItem(
                listOfXDailyTrendItemValue);
        }
        return DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfXDailyTrendItem(out var listOfXDailyTrendItemValue))
        {
            JsonSerializer.Serialize(writer, listOfXDailyTrendItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks)} contains no valid value to serialize.");
        }
    }
}
