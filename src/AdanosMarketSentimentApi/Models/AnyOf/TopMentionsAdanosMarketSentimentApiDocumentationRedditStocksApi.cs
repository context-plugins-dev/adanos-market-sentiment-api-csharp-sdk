using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top explicit mentions from the selected period, ranked by upvotes
/// </summary>
[JsonConverter(typeof(TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApiConverter))]
public record TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi
{
    private readonly Optional<IReadOnlyList<TopMention>> _listOfTopMentionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi(Optional<IReadOnlyList<TopMention>> listOfTopMentionValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfTopMentionValue = listOfTopMentionValue;
        _unknownValue = unknownValue;
    }

    public static TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi ListOfTopMention(IReadOnlyList<TopMention> value) =>
        new(Optional<IReadOnlyList<TopMention>>.Some(value), default);

    internal static TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfTopMention([NotNullWhen(true)] out IReadOnlyList<TopMention>? value) =>
        _listOfTopMentionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<TopMention>, TResult> onListOfTopMention,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfTopMention(out var listOfTopMentionValue) => onListOfTopMention(listOfTopMentionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<TopMention>> onListOfTopMention, Action<JsonElement> otherwise)
    {
        if (TryGetListOfTopMention(out var listOfTopMentionValue)) onListOfTopMention(listOfTopMentionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi)} holds no value.");
    }

    public virtual bool Equals(TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfTopMention(out var value) => other.TryGetListOfTopMention(out var otherValue)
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

        if (TryGetListOfTopMention(out var listOfTopMentionValue))
        {
            hash.Add(0);
            hash.AddValue(listOfTopMentionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApiConverter : JsonConverter<TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi>
{
    public override TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<TopMention>>(root, options, out var listOfTopMentionValue))
        {
            return TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi.ListOfTopMention(
                listOfTopMentionValue);
        }
        return TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfTopMention(out var listOfTopMentionValue))
        {
            JsonSerializer.Serialize(writer, listOfTopMentionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi)} contains no valid value to serialize.");
        }
    }
}
