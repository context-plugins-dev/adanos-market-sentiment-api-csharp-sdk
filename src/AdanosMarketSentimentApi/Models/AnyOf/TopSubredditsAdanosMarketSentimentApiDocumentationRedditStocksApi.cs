using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top subreddits by attributed mention count
/// </summary>
[JsonConverter(typeof(TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApiConverter))]
public record TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi
{
    private readonly Optional<IReadOnlyList<SubredditCountModel>> _listOfSubredditCountModelValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi(Optional<IReadOnlyList<SubredditCountModel>> listOfSubredditCountModelValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfSubredditCountModelValue = listOfSubredditCountModelValue;
        _unknownValue = unknownValue;
    }

    public static TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi ListOfSubredditCountModel(IReadOnlyList<SubredditCountModel> value) =>
        new(Optional<IReadOnlyList<SubredditCountModel>>.Some(value), default);

    internal static TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfSubredditCountModel([NotNullWhen(true)] out IReadOnlyList<SubredditCountModel>? value) =>
        _listOfSubredditCountModelValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<SubredditCountModel>, TResult> onListOfSubredditCountModel,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfSubredditCountModel(
                out var listOfSubredditCountModelValue) => onListOfSubredditCountModel(listOfSubredditCountModelValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<SubredditCountModel>> onListOfSubredditCountModel,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfSubredditCountModel(out var listOfSubredditCountModelValue)) onListOfSubredditCountModel(
            listOfSubredditCountModelValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi)} holds no value.");
    }

    public virtual bool Equals(TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfSubredditCountModel(out var value) => other.TryGetListOfSubredditCountModel(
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

        if (TryGetListOfSubredditCountModel(out var listOfSubredditCountModelValue))
        {
            hash.Add(0);
            hash.AddValue(listOfSubredditCountModelValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApiConverter : JsonConverter<TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi>
{
    public override TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<SubredditCountModel>>(
            root,
            options,
            out var listOfSubredditCountModelValue))
        {
            return TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi.ListOfSubredditCountModel(
                listOfSubredditCountModelValue);
        }
        return TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetListOfSubredditCountModel(out var listOfSubredditCountModelValue))
        {
            JsonSerializer.Serialize(writer, listOfSubredditCountModelValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi)} contains no valid value to serialize.");
        }
    }
}
