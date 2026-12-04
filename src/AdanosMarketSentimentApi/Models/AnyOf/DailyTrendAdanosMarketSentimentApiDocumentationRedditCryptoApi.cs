using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Daily attributed mention breakdown for the selected period, with sentiment and buzz_score
/// </summary>
[JsonConverter(typeof(DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApiConverter))]
public record DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi
{
    private readonly Optional<IReadOnlyList<CryptoDailyTrendItem>> _listOfCryptoDailyTrendItemValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi(Optional<IReadOnlyList<CryptoDailyTrendItem>> listOfCryptoDailyTrendItemValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfCryptoDailyTrendItemValue = listOfCryptoDailyTrendItemValue;
        _unknownValue = unknownValue;
    }

    public static DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi ListOfCryptoDailyTrendItem(IReadOnlyList<CryptoDailyTrendItem> value) =>
        new(Optional<IReadOnlyList<CryptoDailyTrendItem>>.Some(value), default);

    internal static DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfCryptoDailyTrendItem([NotNullWhen(true)] out IReadOnlyList<CryptoDailyTrendItem>? value) =>
        _listOfCryptoDailyTrendItemValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<CryptoDailyTrendItem>, TResult> onListOfCryptoDailyTrendItem,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfCryptoDailyTrendItem(
                out var listOfCryptoDailyTrendItemValue) => onListOfCryptoDailyTrendItem(
                listOfCryptoDailyTrendItemValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<CryptoDailyTrendItem>> onListOfCryptoDailyTrendItem,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfCryptoDailyTrendItem(out var listOfCryptoDailyTrendItemValue)) onListOfCryptoDailyTrendItem(
            listOfCryptoDailyTrendItemValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi)} holds no value.");
    }

    public virtual bool Equals(DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfCryptoDailyTrendItem(out var value) => other.TryGetListOfCryptoDailyTrendItem(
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

        if (TryGetListOfCryptoDailyTrendItem(out var listOfCryptoDailyTrendItemValue))
        {
            hash.Add(0);
            hash.AddValue(listOfCryptoDailyTrendItemValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApiConverter : JsonConverter<DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi>
{
    public override DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<CryptoDailyTrendItem>>(
            root,
            options,
            out var listOfCryptoDailyTrendItemValue))
        {
            return DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi.ListOfCryptoDailyTrendItem(
                listOfCryptoDailyTrendItemValue);
        }
        return DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfCryptoDailyTrendItem(out var listOfCryptoDailyTrendItemValue))
        {
            JsonSerializer.Serialize(writer, listOfCryptoDailyTrendItemValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DailyTrendAdanosMarketSentimentApiDocumentationRedditCryptoApi)} contains no valid value to serialize.");
        }
    }
}
