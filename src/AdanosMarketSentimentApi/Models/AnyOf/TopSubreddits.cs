using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top subreddits by mentions
/// </summary>
[JsonConverter(typeof(TopSubredditsConverter))]
public record TopSubreddits
{
    private readonly Optional<IReadOnlyList<CryptoSubredditCount>> _listOfCryptoSubredditCountValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopSubreddits(Optional<IReadOnlyList<CryptoSubredditCount>> listOfCryptoSubredditCountValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfCryptoSubredditCountValue = listOfCryptoSubredditCountValue;
        _unknownValue = unknownValue;
    }

    public static TopSubreddits ListOfCryptoSubredditCount(IReadOnlyList<CryptoSubredditCount> value) =>
        new(Optional<IReadOnlyList<CryptoSubredditCount>>.Some(value), default);

    internal static TopSubreddits Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfCryptoSubredditCount([NotNullWhen(true)] out IReadOnlyList<CryptoSubredditCount>? value) =>
        _listOfCryptoSubredditCountValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<CryptoSubredditCount>, TResult> onListOfCryptoSubredditCount,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfCryptoSubredditCount(
                out var listOfCryptoSubredditCountValue) => onListOfCryptoSubredditCount(
                listOfCryptoSubredditCountValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TopSubreddits)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<CryptoSubredditCount>> onListOfCryptoSubredditCount,
        Action<JsonElement> otherwise)
    {
        if (TryGetListOfCryptoSubredditCount(out var listOfCryptoSubredditCountValue)) onListOfCryptoSubredditCount(
            listOfCryptoSubredditCountValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TopSubreddits)} holds no value.");
    }

    public virtual bool Equals(TopSubreddits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfCryptoSubredditCount(out var value) => other.TryGetListOfCryptoSubredditCount(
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

        if (TryGetListOfCryptoSubredditCount(out var listOfCryptoSubredditCountValue))
        {
            hash.Add(0);
            hash.AddValue(listOfCryptoSubredditCountValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopSubredditsConverter : JsonConverter<TopSubreddits>
{
    public override TopSubreddits Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<CryptoSubredditCount>>(
            root,
            options,
            out var listOfCryptoSubredditCountValue))
        {
            return TopSubreddits.ListOfCryptoSubredditCount(listOfCryptoSubredditCountValue);
        }
        return TopSubreddits.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TopSubreddits value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfCryptoSubredditCount(out var listOfCryptoSubredditCountValue))
        {
            JsonSerializer.Serialize(writer, listOfCryptoSubredditCountValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TopSubreddits)} contains no valid value to serialize.");
        }
    }
}
