using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top X authors in the selected period with mentions, sentiment_score, buzz_score and deprecated count alias
/// </summary>
[JsonConverter(typeof(TopAuthorsConverter))]
public record TopAuthors
{
    private readonly Optional<IReadOnlyList<XTopAuthor>> _listOfXTopAuthorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopAuthors(Optional<IReadOnlyList<XTopAuthor>> listOfXTopAuthorValue, Optional<UnknownArm> unknownValue)
    {
        _listOfXTopAuthorValue = listOfXTopAuthorValue;
        _unknownValue = unknownValue;
    }

    public static TopAuthors ListOfXTopAuthor(IReadOnlyList<XTopAuthor> value) =>
        new(Optional<IReadOnlyList<XTopAuthor>>.Some(value), default);

    internal static TopAuthors Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfXTopAuthor([NotNullWhen(true)] out IReadOnlyList<XTopAuthor>? value) =>
        _listOfXTopAuthorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<XTopAuthor>, TResult> onListOfXTopAuthor,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfXTopAuthor(out var listOfXTopAuthorValue) => onListOfXTopAuthor(listOfXTopAuthorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TopAuthors)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<XTopAuthor>> onListOfXTopAuthor, Action<JsonElement> otherwise)
    {
        if (TryGetListOfXTopAuthor(out var listOfXTopAuthorValue)) onListOfXTopAuthor(listOfXTopAuthorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TopAuthors)} holds no value.");
    }

    public virtual bool Equals(TopAuthors? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfXTopAuthor(out var value) => other.TryGetListOfXTopAuthor(out var otherValue)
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

        if (TryGetListOfXTopAuthor(out var listOfXTopAuthorValue))
        {
            hash.Add(0);
            hash.AddValue(listOfXTopAuthorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopAuthorsConverter : JsonConverter<TopAuthors>
{
    public override TopAuthors Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<XTopAuthor>>(root, options, out var listOfXTopAuthorValue))
        {
            return TopAuthors.ListOfXTopAuthor(listOfXTopAuthorValue);
        }
        return TopAuthors.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TopAuthors value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfXTopAuthor(out var listOfXTopAuthorValue))
        {
            JsonSerializer.Serialize(writer, listOfXTopAuthorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TopAuthors)} contains no valid value to serialize.");
        }
    }
}
