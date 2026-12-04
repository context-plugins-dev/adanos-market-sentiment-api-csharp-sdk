using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Sentiment label (positive/negative/neutral)
/// </summary>
[JsonConverter(typeof(SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApiConverter))]
public record SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi
{
    private readonly Optional<string> _stringValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi(Optional<string> stringValue,
        Optional<UnknownArm> unknownValue)
    {
        _stringValue = stringValue;
        _unknownValue = unknownValue;
    }

    public static SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi String(string value) =>
        new(Optional<string>.Some(value), default);

    internal static SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetString([NotNullWhen(true)] out string? value) => _stringValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi(string value) =>
        String(value);

    public TResult Match<TResult>(Func<string, TResult> onString, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetString(out var stringValue) => onString(stringValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi)} holds no value.")
        };

    public void Match(Action<string> onString, Action<JsonElement> otherwise)
    {
        if (TryGetString(out var stringValue)) onString(stringValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi)} holds no value.");
    }

    public virtual bool Equals(SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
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

        if (TryGetString(out var stringValue))
        {
            hash.Add(0);
            hash.AddValue(stringValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApiConverter : JsonConverter<SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi>
{
    public override SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.String)
        {
            var value = root.GetString()!;
            return SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi.String(value);
        }
        return SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi value,
        JsonSerializerOptions options)
    {
        if (value.TryGetString(out var stringValue))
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
                $"{nameof(SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi)} contains no valid value to serialize.");
        }
    }
}
