using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Structured search-parameter error or normalized-query validation message
/// </summary>
[JsonConverter(typeof(DetailAdanosMarketSentimentApiDocumentationNewsStocksApiConverter))]
public record DetailAdanosMarketSentimentApiDocumentationNewsStocksApi
{
    private readonly Optional<InvalidSearchParametersErrorDetail> _invalidSearchParametersErrorDetailValue;

    private readonly Optional<string> _stringValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private DetailAdanosMarketSentimentApiDocumentationNewsStocksApi(Optional<InvalidSearchParametersErrorDetail> invalidSearchParametersErrorDetailValue,
        Optional<string> stringValue,
        Optional<UnknownArm> unknownValue)
    {
        _invalidSearchParametersErrorDetailValue = invalidSearchParametersErrorDetailValue;
        _stringValue = stringValue;
        _unknownValue = unknownValue;
    }

    public static DetailAdanosMarketSentimentApiDocumentationNewsStocksApi InvalidSearchParametersErrorDetail(InvalidSearchParametersErrorDetail value) =>
        new(Optional<InvalidSearchParametersErrorDetail>.Some(value), default, default);

    public static DetailAdanosMarketSentimentApiDocumentationNewsStocksApi String(string value) =>
        new(default, Optional<string>.Some(value), default);

    internal static DetailAdanosMarketSentimentApiDocumentationNewsStocksApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetInvalidSearchParametersErrorDetail([NotNullWhen(true)] out InvalidSearchParametersErrorDetail? value) =>
        _invalidSearchParametersErrorDetailValue.TryGetValue(out value);

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator DetailAdanosMarketSentimentApiDocumentationNewsStocksApi(InvalidSearchParametersErrorDetail value) =>
        InvalidSearchParametersErrorDetail(value);

    public static implicit operator DetailAdanosMarketSentimentApiDocumentationNewsStocksApi(string value) =>
        String(value);

    public TResult Match<TResult>(Func<InvalidSearchParametersErrorDetail, TResult> onInvalidSearchParametersErrorDetail,
        Func<string, TResult> onString,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidSearchParametersErrorDetail(
                out var invalidSearchParametersErrorDetailValue) => onInvalidSearchParametersErrorDetail(
                invalidSearchParametersErrorDetailValue),
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(DetailAdanosMarketSentimentApiDocumentationNewsStocksApi)} holds no value.")
        };

    public void Match(Action<InvalidSearchParametersErrorDetail> onInvalidSearchParametersErrorDetail,
        Action<string> onString,
        Action<JsonElement> otherwise)
    {
        if (TryGetInvalidSearchParametersErrorDetail(
            out var invalidSearchParametersErrorDetailValue)) onInvalidSearchParametersErrorDetail(
            invalidSearchParametersErrorDetailValue);
        else if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(DetailAdanosMarketSentimentApiDocumentationNewsStocksApi)} holds no value.");
    }

    public virtual bool Equals(DetailAdanosMarketSentimentApiDocumentationNewsStocksApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetInvalidSearchParametersErrorDetail(
                out var value) => other.TryGetInvalidSearchParametersErrorDetail(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetString(out var value) => other.TryGetString(out var otherValue)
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

        if (TryGetInvalidSearchParametersErrorDetail(out var invalidSearchParametersErrorDetailValue))
        {
            hash.Add(0);
            hash.AddValue(invalidSearchParametersErrorDetailValue);
        }
        else if (TryGetString(out var stringValue))
        {
            hash.Add(1);
            hash.AddValue(stringValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DetailAdanosMarketSentimentApiDocumentationNewsStocksApiConverter : JsonConverter<DetailAdanosMarketSentimentApiDocumentationNewsStocksApi>
{
    public override DetailAdanosMarketSentimentApiDocumentationNewsStocksApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<InvalidSearchParametersErrorDetail>(
            root,
            options,
            out var invalidSearchParametersErrorDetailValue))
        {
            return DetailAdanosMarketSentimentApiDocumentationNewsStocksApi.InvalidSearchParametersErrorDetail(
                invalidSearchParametersErrorDetailValue);
        }
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return DetailAdanosMarketSentimentApiDocumentationNewsStocksApi.String(value);
        }
        return DetailAdanosMarketSentimentApiDocumentationNewsStocksApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        DetailAdanosMarketSentimentApiDocumentationNewsStocksApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetInvalidSearchParametersErrorDetail(out var invalidSearchParametersErrorDetailValue))
        {
            JsonSerializer.Serialize(writer, invalidSearchParametersErrorDetailValue, options);
        }
        else if (value.TryGetString(out var stringValue))
        {
            JsonSerializer.Serialize(writer, stringValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(DetailAdanosMarketSentimentApiDocumentationNewsStocksApi)} contains no valid value to serialize.");
        }
    }
}
