using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Daily mention breakdown for the selected period, with sentiment and buzz_score
/// </summary>
[JsonConverter(typeof(DailyTrendConverter))]
public record DailyTrend
{
    private readonly Optional<IReadOnlyList<DailyTrendItem>> _listOfDailyTrendItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DailyTrend(Optional<IReadOnlyList<DailyTrendItem>> listOfDailyTrendItemValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfDailyTrendItemValue = listOfDailyTrendItemValue;
        _unknownValue = unknownValue;
    }

    public static DailyTrend ListOfDailyTrendItem(IReadOnlyList<DailyTrendItem> value) =>
        new(Optional<IReadOnlyList<DailyTrendItem>>.Some(value), default);

    internal static DailyTrend Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfDailyTrendItem([NotNullWhen(true)] out IReadOnlyList<DailyTrendItem>? value) =>
        _listOfDailyTrendItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<DailyTrendItem>, TResult> onListOfDailyTrendItem,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfDailyTrendItem(out var listOfDailyTrendItemValue) => onListOfDailyTrendItem(
                listOfDailyTrendItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(DailyTrend)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<DailyTrendItem>> onListOfDailyTrendItem, Action<JsonElement> otherwise)
    {
        if (TryGetListOfDailyTrendItem(out var listOfDailyTrendItemValue)) onListOfDailyTrendItem(
            listOfDailyTrendItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(DailyTrend)} holds no value.");
    }

    public virtual bool Equals(DailyTrend? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfDailyTrendItem(out var value) => other.TryGetListOfDailyTrendItem(out var otherValue)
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

        if (TryGetListOfDailyTrendItem(out var listOfDailyTrendItemValue))
        {
            hash.Add(0);
            hash.AddValue(listOfDailyTrendItemValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DailyTrendConverter : JsonConverter<DailyTrend>
{
    public override DailyTrend Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<DailyTrendItem>>(
            root,
            options,
            out var listOfDailyTrendItemValue))
        {
            return DailyTrend.ListOfDailyTrendItem(listOfDailyTrendItemValue);
        }
        return DailyTrend.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, DailyTrend value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfDailyTrendItem(out var listOfDailyTrendItemValue))
        {
            JsonSerializer.Serialize(writer, listOfDailyTrendItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(DailyTrend)} contains no valid value to serialize.");
        }
    }
}
