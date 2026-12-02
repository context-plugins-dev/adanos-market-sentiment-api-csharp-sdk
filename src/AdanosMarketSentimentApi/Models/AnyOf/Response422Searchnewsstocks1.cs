using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(Response422Searchnewsstocks1Converter))]
public record Response422Searchnewsstocks1
{
    private readonly Optional<InvalidSearchParametersError> _invalidSearchParametersErrorValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Response422Searchnewsstocks1(Optional<InvalidSearchParametersError> invalidSearchParametersErrorValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidSearchParametersErrorValue = invalidSearchParametersErrorValue;
        _httpValidationErrorValue = httpValidationErrorValue;
        _unknownValue = unknownValue;
    }

    public static Response422Searchnewsstocks1 InvalidSearchParametersError(InvalidSearchParametersError value) =>
        new(Optional<InvalidSearchParametersError>.Some(value), default, default);

    public static Response422Searchnewsstocks1 HttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    internal static Response422Searchnewsstocks1 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidSearchParametersError([NotNullWhen(true)] out InvalidSearchParametersError? value) =>
        _invalidSearchParametersErrorValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Response422Searchnewsstocks1(InvalidSearchParametersError value) =>
        InvalidSearchParametersError(value);

    public static implicit operator Response422Searchnewsstocks1(HttpValidationError value) =>
        HttpValidationError(value);

    public TResult Match<TResult>(Func<InvalidSearchParametersError, TResult> onInvalidSearchParametersError,
        Func<HttpValidationError, TResult> onHttpValidationError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidSearchParametersError(
                out var invalidSearchParametersErrorValue) => onInvalidSearchParametersError(
                invalidSearchParametersErrorValue),
            _ when TryGetHttpValidationError(out var httpValidationErrorValue) => onHttpValidationError(
                httpValidationErrorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Response422Searchnewsstocks1)} holds no value.")
        };

    public void Match(Action<InvalidSearchParametersError> onInvalidSearchParametersError,
        Action<HttpValidationError> onHttpValidationError,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidSearchParametersError(
            out var invalidSearchParametersErrorValue)) onInvalidSearchParametersError(
            invalidSearchParametersErrorValue);
        else if (TryGetHttpValidationError(out var httpValidationErrorValue)) onHttpValidationError(
            httpValidationErrorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Response422Searchnewsstocks1)} holds no value.");
    }
}

file sealed class Response422Searchnewsstocks1Converter : JsonConverter<Response422Searchnewsstocks1>
{
    public override Response422Searchnewsstocks1 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidSearchParametersError>(
            root,
            options,
            out var invalidSearchParametersErrorValue))
        {
            return Response422Searchnewsstocks1.InvalidSearchParametersError(invalidSearchParametersErrorValue);
        }
        if (JsonSerializer.TryDeserialize<HttpValidationError>(root, options, out var httpValidationErrorValue))
        {
            return Response422Searchnewsstocks1.HttpValidationError(httpValidationErrorValue);
        }
        return Response422Searchnewsstocks1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Response422Searchnewsstocks1 value, JsonSerializerOptions options)
    {
        if (value.TryGetInvalidSearchParametersError(out var invalidSearchParametersErrorValue))
        {
            JsonSerializer.Serialize(writer, invalidSearchParametersErrorValue, options);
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
            throw new JsonException($"{nameof(Response422Searchnewsstocks1)} contains no valid value to serialize.");
        }
    }
}
