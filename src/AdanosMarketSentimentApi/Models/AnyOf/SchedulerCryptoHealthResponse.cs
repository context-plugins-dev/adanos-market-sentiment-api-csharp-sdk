using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(SchedulerCryptoHealthResponseConverter))]
public record SchedulerCryptoHealthResponse
{
    private readonly Optional<CryptoSchedulerStatus> _cryptoSchedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SchedulerCryptoHealthResponse(Optional<CryptoSchedulerStatus> cryptoSchedulerStatusValue,
        Optional<UnknownArm> unknownValue)
    {
        _cryptoSchedulerStatusValue = cryptoSchedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static SchedulerCryptoHealthResponse CryptoSchedulerStatus(CryptoSchedulerStatus value) =>
        new(Optional<CryptoSchedulerStatus>.Some(value), default);

    internal static SchedulerCryptoHealthResponse Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCryptoSchedulerStatus([NotNullWhen(true)] out CryptoSchedulerStatus? value) =>
        _cryptoSchedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SchedulerCryptoHealthResponse(CryptoSchedulerStatus value) =>
        CryptoSchedulerStatus(value);

    public TResult Match<TResult>(Func<CryptoSchedulerStatus, TResult> onCryptoSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue) => onCryptoSchedulerStatus(
                cryptoSchedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SchedulerCryptoHealthResponse)} holds no value.")
        };

    public void Match(Action<CryptoSchedulerStatus> onCryptoSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue)) onCryptoSchedulerStatus(
            cryptoSchedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SchedulerCryptoHealthResponse)} holds no value.");
    }

    public virtual bool Equals(SchedulerCryptoHealthResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCryptoSchedulerStatus(out var value) => other.TryGetCryptoSchedulerStatus(out var otherValue)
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

        if (TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue))
        {
            hash.Add(0);
            hash.AddValue(cryptoSchedulerStatusValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SchedulerCryptoHealthResponseConverter : JsonConverter<SchedulerCryptoHealthResponse>
{
    public override SchedulerCryptoHealthResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CryptoSchedulerStatus>(root, options, out var cryptoSchedulerStatusValue))
        {
            return SchedulerCryptoHealthResponse.CryptoSchedulerStatus(cryptoSchedulerStatusValue);
        }
        return SchedulerCryptoHealthResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        SchedulerCryptoHealthResponse value,
        JsonSerializerOptions options)
    {
        if (value.TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue))
        {
            JsonSerializer.Serialize(writer, cryptoSchedulerStatusValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(SchedulerCryptoHealthResponse)} contains no valid value to serialize.");
        }
    }
}
