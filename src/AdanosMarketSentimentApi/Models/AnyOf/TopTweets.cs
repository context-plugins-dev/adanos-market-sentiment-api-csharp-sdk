using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top tweets from the selected period, ranked by engagement (likes + retweets)
/// </summary>
[JsonConverter(typeof(TopTweetsConverter))]
public record TopTweets
{
    private readonly Optional<IReadOnlyList<XTopTweet>> _listOfXTopTweetValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopTweets(Optional<IReadOnlyList<XTopTweet>> listOfXTopTweetValue, Optional<UnknownArm> unknownValue)
    {
        _listOfXTopTweetValue = listOfXTopTweetValue;
        _unknownValue = unknownValue;
    }

    public static TopTweets ListOfXTopTweet(IReadOnlyList<XTopTweet> value) =>
        new(Optional<IReadOnlyList<XTopTweet>>.Some(value), default);

    internal static TopTweets Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfXTopTweet([NotNullWhen(true)] out IReadOnlyList<XTopTweet>? value) =>
        _listOfXTopTweetValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<XTopTweet>, TResult> onListOfXTopTweet,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfXTopTweet(out var listOfXTopTweetValue) => onListOfXTopTweet(listOfXTopTweetValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TopTweets)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<XTopTweet>> onListOfXTopTweet, Action<JsonElement> otherwise)
    {
        if (TryGetListOfXTopTweet(out var listOfXTopTweetValue)) onListOfXTopTweet(listOfXTopTweetValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TopTweets)} holds no value.");
    }

    public virtual bool Equals(TopTweets? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfXTopTweet(out var value) => other.TryGetListOfXTopTweet(out var otherValue)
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

        if (TryGetListOfXTopTweet(out var listOfXTopTweetValue))
        {
            hash.Add(0);
            hash.AddValue(listOfXTopTweetValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopTweetsConverter : JsonConverter<TopTweets>
{
    public override TopTweets Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<XTopTweet>>(root, options, out var listOfXTopTweetValue))
        {
            return TopTweets.ListOfXTopTweet(listOfXTopTweetValue);
        }
        return TopTweets.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TopTweets value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfXTopTweet(out var listOfXTopTweetValue))
        {
            JsonSerializer.Serialize(writer, listOfXTopTweetValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TopTweets)} contains no valid value to serialize.");
        }
    }
}
