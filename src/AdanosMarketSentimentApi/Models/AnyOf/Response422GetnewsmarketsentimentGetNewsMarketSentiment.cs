using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(Response422GetnewsmarketsentimentGetNewsMarketSentimentConverter))]
public record Response422GetnewsmarketsentimentGetNewsMarketSentiment
{
    private readonly Optional<InvalidPeriodError> _invalidPeriodErrorValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Response422GetnewsmarketsentimentGetNewsMarketSentiment(Optional<InvalidPeriodError> invalidPeriodErrorValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidPeriodErrorValue = invalidPeriodErrorValue;
        _httpValidationErrorValue = httpValidationErrorValue;
        _unknownValue = unknownValue;
    }

    public static Response422GetnewsmarketsentimentGetNewsMarketSentiment InvalidPeriodError(InvalidPeriodError value) =>
        new(Optional<InvalidPeriodError>.Some(value), default, default);

    public static Response422GetnewsmarketsentimentGetNewsMarketSentiment HttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    internal static Response422GetnewsmarketsentimentGetNewsMarketSentiment Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidPeriodError([NotNullWhen(true)] out InvalidPeriodError? value) =>
        _invalidPeriodErrorValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Response422GetnewsmarketsentimentGetNewsMarketSentiment(InvalidPeriodError value) =>
        InvalidPeriodError(value);

    public static implicit operator Response422GetnewsmarketsentimentGetNewsMarketSentiment(HttpValidationError value) =>
        HttpValidationError(value);

    public TResult Match<TResult>(Func<InvalidPeriodError, TResult> onInvalidPeriodError,
        Func<HttpValidationError, TResult> onHttpValidationError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidPeriodError(out var invalidPeriodErrorValue) => onInvalidPeriodError(
                invalidPeriodErrorValue),
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(Response422GetnewsmarketsentimentGetNewsMarketSentiment)} holds no value.")
        };

    public void Match(Action<InvalidPeriodError> onInvalidPeriodError,
        Action<HttpValidationError> onHttpValidationError,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidPeriodError(out var invalidPeriodErrorValue)) onInvalidPeriodError(invalidPeriodErrorValue);
        else if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(Response422GetnewsmarketsentimentGetNewsMarketSentiment)} holds no value.");
    }

    public virtual bool Equals(Response422GetnewsmarketsentimentGetNewsMarketSentiment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInvalidPeriodError(out var value) => other.TryGetInvalidPeriodError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetHttpValidationError(out var value) => other.TryGetHttpValidationError(out var otherValue)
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

        if (TryGetInvalidPeriodError(out var invalidPeriodErrorValue))
        {
            hash.Add(0);
            hash.AddValue(invalidPeriodErrorValue);
        }
        else if (TryGetHttpValidationError(out var httpValidationErrorValue))
        {
            hash.Add(1);
            hash.AddValue(httpValidationErrorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class Response422GetnewsmarketsentimentGetNewsMarketSentimentConverter : JsonConverter<Response422GetnewsmarketsentimentGetNewsMarketSentiment>
{
    public override Response422GetnewsmarketsentimentGetNewsMarketSentiment Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidPeriodError>(root, options, out var invalidPeriodErrorValue))
        {
            return Response422GetnewsmarketsentimentGetNewsMarketSentiment.InvalidPeriodError(invalidPeriodErrorValue);
        }
        if (JsonSerializer.TryDeserialize<HttpValidationError>(root, options, out var httpValidationErrorValue))
        {
            return Response422GetnewsmarketsentimentGetNewsMarketSentiment.HttpValidationError(
                httpValidationErrorValue);
        }
        return Response422GetnewsmarketsentimentGetNewsMarketSentiment.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Response422GetnewsmarketsentimentGetNewsMarketSentiment value,
        JsonSerializerOptions options)
    {
        if (value.TryGetInvalidPeriodError(out var invalidPeriodErrorValue))
        {
            JsonSerializer.Serialize(writer, invalidPeriodErrorValue, options);
        }
        else if (value.TryGetHttpValidationError(out var httpValidationErrorValue))
        {
            JsonSerializer.Serialize(writer, httpValidationErrorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(Response422GetnewsmarketsentimentGetNewsMarketSentiment)} contains no valid value to serialize.");
        }
    }
}
