using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(Response422SearchredditcryptoSearchRedditCryptoConverter))]
public record Response422SearchredditcryptoSearchRedditCrypto
{
    private readonly Optional<InvalidSearchParametersError> _invalidSearchParametersErrorValue;

    private readonly Optional<HttpValidationError> _httpValidationErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Response422SearchredditcryptoSearchRedditCrypto(Optional<InvalidSearchParametersError> invalidSearchParametersErrorValue,
        Optional<HttpValidationError> httpValidationErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidSearchParametersErrorValue = invalidSearchParametersErrorValue;
        _httpValidationErrorValue = httpValidationErrorValue;
        _unknownValue = unknownValue;
    }

    public static Response422SearchredditcryptoSearchRedditCrypto InvalidSearchParametersError(InvalidSearchParametersError value) =>
        new(Optional<InvalidSearchParametersError>.Some(value), default, default);

    public static Response422SearchredditcryptoSearchRedditCrypto HttpValidationError(HttpValidationError value) =>
        new(default, Optional<HttpValidationError>.Some(value), default);

    internal static Response422SearchredditcryptoSearchRedditCrypto Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidSearchParametersError([NotNullWhen(true)] out InvalidSearchParametersError? value) =>
        _invalidSearchParametersErrorValue.TryGetValue(out value);

    public bool TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value) =>
        _httpValidationErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Response422SearchredditcryptoSearchRedditCrypto(InvalidSearchParametersError value) =>
        InvalidSearchParametersError(value);

    public static implicit operator Response422SearchredditcryptoSearchRedditCrypto(HttpValidationError value) =>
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
            _ => throw new InvalidOperationException(
                $"{nameof(Response422SearchredditcryptoSearchRedditCrypto)} holds no value.")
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
        else throw new InvalidOperationException(
            $"{nameof(Response422SearchredditcryptoSearchRedditCrypto)} holds no value.");
    }

    public virtual bool Equals(Response422SearchredditcryptoSearchRedditCrypto? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInvalidSearchParametersError(out var value) => other.TryGetInvalidSearchParametersError(
                    out var otherValue)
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

        if (TryGetInvalidSearchParametersError(out var invalidSearchParametersErrorValue))
        {
            hash.Add(0);
            hash.AddValue(invalidSearchParametersErrorValue);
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

file sealed class Response422SearchredditcryptoSearchRedditCryptoConverter : JsonConverter<Response422SearchredditcryptoSearchRedditCrypto>
{
    public override Response422SearchredditcryptoSearchRedditCrypto Read(ref Utf8JsonReader reader,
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
            return Response422SearchredditcryptoSearchRedditCrypto.InvalidSearchParametersError(
                invalidSearchParametersErrorValue);
        }
        if (JsonSerializer.TryDeserialize<HttpValidationError>(root, options, out var httpValidationErrorValue))
        {
            return Response422SearchredditcryptoSearchRedditCrypto.HttpValidationError(httpValidationErrorValue);
        }
        return Response422SearchredditcryptoSearchRedditCrypto.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        Response422SearchredditcryptoSearchRedditCrypto value,
        JsonSerializerOptions options)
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
            throw new JsonException(
                $"{nameof(Response422SearchredditcryptoSearchRedditCrypto)} contains no valid value to serialize.");
        }
    }
}
