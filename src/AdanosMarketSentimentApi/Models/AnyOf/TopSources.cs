using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Top sources by mention count
/// </summary>
[JsonConverter(typeof(TopSourcesConverter))]
public record TopSources
{
    private readonly Optional<IReadOnlyList<NewsSourceCount>> _listOfNewsSourceCountValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private TopSources(Optional<IReadOnlyList<NewsSourceCount>> listOfNewsSourceCountValue,
        Optional<UnknownArm> unknownValue)
    {
        _listOfNewsSourceCountValue = listOfNewsSourceCountValue;
        _unknownValue = unknownValue;
    }

    public static TopSources ListOfNewsSourceCount(IReadOnlyList<NewsSourceCount> value) =>
        new(Optional<IReadOnlyList<NewsSourceCount>>.Some(value), default);

    internal static TopSources Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetListOfNewsSourceCount([NotNullWhen(true)] out IReadOnlyList<NewsSourceCount>? value) =>
        _listOfNewsSourceCountValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<IReadOnlyList<NewsSourceCount>, TResult> onListOfNewsSourceCount,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetListOfNewsSourceCount(out var listOfNewsSourceCountValue) => onListOfNewsSourceCount(
                listOfNewsSourceCountValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(TopSources)} holds no value.")
        };

    public void Match(Action<IReadOnlyList<NewsSourceCount>> onListOfNewsSourceCount, Action<JsonElement> otherwise)
    {
        if (TryGetListOfNewsSourceCount(out var listOfNewsSourceCountValue)) onListOfNewsSourceCount(
            listOfNewsSourceCountValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(TopSources)} holds no value.");
    }

    public virtual bool Equals(TopSources? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetListOfNewsSourceCount(out var value) => other.TryGetListOfNewsSourceCount(out var otherValue)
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

        if (TryGetListOfNewsSourceCount(out var listOfNewsSourceCountValue))
        {
            hash.Add(0);
            hash.AddValue(listOfNewsSourceCountValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class TopSourcesConverter : JsonConverter<TopSources>
{
    public override TopSources Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<IReadOnlyList<NewsSourceCount>>(
            root,
            options,
            out var listOfNewsSourceCountValue))
        {
            return TopSources.ListOfNewsSourceCount(listOfNewsSourceCountValue);
        }
        return TopSources.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, TopSources value, JsonSerializerOptions options)
    {
        if (value.TryGetListOfNewsSourceCount(out var listOfNewsSourceCountValue))
        {
            JsonSerializer.Serialize(writer, listOfNewsSourceCountValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(TopSources)} contains no valid value to serialize.");
        }
    }
}
