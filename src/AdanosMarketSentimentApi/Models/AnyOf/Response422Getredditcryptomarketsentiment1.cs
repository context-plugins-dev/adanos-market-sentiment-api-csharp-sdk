using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(Response422Getredditcryptomarketsentiment1Converter))]
public record Response422Getredditcryptomarketsentiment1
{
    private readonly Optional<InvalidPeriodError> _invalidPeriodErrorValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Response422Getredditcryptomarketsentiment1(Optional<InvalidPeriodError> invalidPeriodErrorValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidPeriodErrorValue = invalidPeriodErrorValue;
        _httpValidationErrorValue = httpValidationErrorValue;
        _unknownValue = unknownValue;
    }

    public static Response422Getredditcryptomarketsentiment1 InvalidPeriodError(InvalidPeriodError value) =>
        new(Optional<InvalidPeriodError>.Some(value), default, default);

    public static Response422Getredditcryptomarketsentiment1 HttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    internal static Response422Getredditcryptomarketsentiment1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidPeriodError([NotNullWhen(true)] out InvalidPeriodError? value) =>
        _invalidPeriodErrorValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Response422Getredditcryptomarketsentiment1(InvalidPeriodError value) =>
        InvalidPeriodError(value);

    public static implicit operator Response422Getredditcryptomarketsentiment1(HttpValidationError value) =>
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
                $"{nameof(Response422Getredditcryptomarketsentiment1)} holds no value.")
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
            $"{nameof(Response422Getredditcryptomarketsentiment1)} holds no value.");
    }
}

file sealed class Response422Getredditcryptomarketsentiment1Converter : JsonConverter<Response422Getredditcryptomarketsentiment1>
{
    public override Response422Getredditcryptomarketsentiment1 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidPeriodError>(root, options, out var invalidPeriodErrorValue))
        {
            return Response422Getredditcryptomarketsentiment1.InvalidPeriodError(invalidPeriodErrorValue);
        }
        if (JsonSerializer.TryDeserialize<HttpValidationError>(root, options, out var httpValidationErrorValue))
        {
            return Response422Getredditcryptomarketsentiment1.HttpValidationError(httpValidationErrorValue);
        }
        return Response422Getredditcryptomarketsentiment1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Response422Getredditcryptomarketsentiment1 value,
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
                $"{nameof(Response422Getredditcryptomarketsentiment1)} contains no valid value to serialize.");
        }
    }
}
