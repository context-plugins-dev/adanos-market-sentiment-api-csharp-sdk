using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top explicit mentions from the selected period, ranked by engagement
/// </summary>
[JsonConverter(typeof(TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiConverter))]
public record TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi
{
    private readonly Optional<IReadOnlyList<CryptoTopMention>> _listOfCryptoTopMentionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi(Optional<IReadOnlyList<CryptoTopMention>> listOfCryptoTopMentionValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfCryptoTopMentionValue = listOfCryptoTopMentionValue;
        _unknownValue = unknownValue;
    }

    public static TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi ListOfCryptoTopMention(IReadOnlyList<CryptoTopMention> value) =>
        new(Optional<IReadOnlyList<CryptoTopMention>>.Some(value), default);

    internal static TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfCryptoTopMention([NotNullWhen(true)] out IReadOnlyList<CryptoTopMention>? value) =>
        _listOfCryptoTopMentionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<CryptoTopMention>, TResult> onListOfCryptoTopMention,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfCryptoTopMention(out var listOfCryptoTopMentionValue) => onListOfCryptoTopMention(
                listOfCryptoTopMentionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<CryptoTopMention>> onListOfCryptoTopMention, Action<JsonElement> otherwise)
    {
        if (TryGetListOfCryptoTopMention(out var listOfCryptoTopMentionValue)) onListOfCryptoTopMention(
            listOfCryptoTopMentionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi)} holds no value.");
    }

    public virtual bool Equals(TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfCryptoTopMention(out var value) => other.TryGetListOfCryptoTopMention(out var otherValue)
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

        if (TryGetListOfCryptoTopMention(out var listOfCryptoTopMentionValue))
        {
            hash.Add(0);
            hash.AddValue(listOfCryptoTopMentionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiConverter : JsonConverter<TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi>
{
    public override TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<CryptoTopMention>>(
            root,
            options,
            out var listOfCryptoTopMentionValue))
        {
            return TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi.ListOfCryptoTopMention(
                listOfCryptoTopMentionValue);
        }
        return TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfCryptoTopMention(out var listOfCryptoTopMentionValue))
        {
            JsonSerializer.Serialize(writer, listOfCryptoTopMentionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi)} contains no valid value to serialize.");
        }
    }
}
