using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

[JsonConverter(typeof(Scheduler2Converter))]
public record Scheduler2
{
    private readonly Optional<CryptoSchedulerStatus> _cryptoSchedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Scheduler2(Optional<CryptoSchedulerStatus> cryptoSchedulerStatusValue, Optional<UnknownArm> unknownValue)
    {
        _cryptoSchedulerStatusValue = cryptoSchedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static Scheduler2 CryptoSchedulerStatus(CryptoSchedulerStatus value) =>
        new(Optional<CryptoSchedulerStatus>.Some(value), default);

    internal static Scheduler2 Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCryptoSchedulerStatus([NotNullWhen(true)] out CryptoSchedulerStatus? value) =>
        _cryptoSchedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Scheduler2(CryptoSchedulerStatus value) => CryptoSchedulerStatus(value);

    public TResult Match<TResult>(Func<CryptoSchedulerStatus, TResult> onCryptoSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue) => onCryptoSchedulerStatus(
                cryptoSchedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Scheduler2)} holds no value.")
        };

    public void Match(Action<CryptoSchedulerStatus> onCryptoSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetCryptoSchedulerStatus(out var cryptoSchedulerStatusValue)) onCryptoSchedulerStatus(
            cryptoSchedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Scheduler2)} holds no value.");
    }
}

file sealed class Scheduler2Converter : JsonConverter<Scheduler2>
{
    public override Scheduler2 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<CryptoSchedulerStatus>(root, options, out var cryptoSchedulerStatusValue))
        {
            return Scheduler2.CryptoSchedulerStatus(cryptoSchedulerStatusValue);
        }
        return Scheduler2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Scheduler2 value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Scheduler2)} contains no valid value to serialize.");
        }
    }
}
