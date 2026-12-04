using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top news mentions from the selected period, ranked by recency
/// </summary>
[JsonConverter(typeof(TopMentionsConverter))]
public record TopMentions
{
    private readonly Optional<IReadOnlyList<NewsTopMention>> _listOfNewsTopMentionValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopMentions(Optional<IReadOnlyList<NewsTopMention>> listOfNewsTopMentionValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfNewsTopMentionValue = listOfNewsTopMentionValue;
        _unknownValue = unknownValue;
    }

    public static TopMentions ListOfNewsTopMention(IReadOnlyList<NewsTopMention> value) =>
        new(Optional<IReadOnlyList<NewsTopMention>>.Some(value), default);

    internal static TopMentions Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfNewsTopMention([NotNullWhen(true)] out IReadOnlyList<NewsTopMention>? value) =>
        _listOfNewsTopMentionValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<NewsTopMention>, TResult> onListOfNewsTopMention,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfNewsTopMention(out var listOfNewsTopMentionValue) => onListOfNewsTopMention(
                listOfNewsTopMentionValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TopMentions)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<NewsTopMention>> onListOfNewsTopMention, Action<JsonElement> otherwise)
    {
        if (TryGetListOfNewsTopMention(out var listOfNewsTopMentionValue)) onListOfNewsTopMention(
            listOfNewsTopMentionValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TopMentions)} holds no value.");
    }

    public virtual bool Equals(TopMentions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfNewsTopMention(out var value) => other.TryGetListOfNewsTopMention(out var otherValue)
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

        if (TryGetListOfNewsTopMention(out var listOfNewsTopMentionValue))
        {
            hash.Add(0);
            hash.AddValue(listOfNewsTopMentionValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopMentionsConverter : JsonConverter<TopMentions>
{
    public override TopMentions Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<NewsTopMention>>(
            root,
            options,
            out var listOfNewsTopMentionValue))
        {
            return TopMentions.ListOfNewsTopMention(listOfNewsTopMentionValue);
        }
        return TopMentions.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TopMentions value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfNewsTopMention(out var listOfNewsTopMentionValue))
        {
            JsonSerializer.Serialize(writer, listOfNewsTopMentionValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TopMentions)} contains no valid value to serialize.");
        }
    }
}
