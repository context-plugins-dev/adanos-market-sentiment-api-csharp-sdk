using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Data collection status
/// </summary>
[JsonConverter(typeof(Scheduler3Converter))]
public record Scheduler3
{
    private readonly Optional<XSchedulerStatus> _xSchedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Scheduler3(Optional<XSchedulerStatus> xSchedulerStatusValue, Optional<UnknownArm> unknownValue)
    {
        _xSchedulerStatusValue = xSchedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static Scheduler3 XSchedulerStatus(XSchedulerStatus value) =>
        new(Optional<XSchedulerStatus>.Some(value), default);

    internal static Scheduler3 Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetXSchedulerStatus([NotNullWhen(true)] out XSchedulerStatus? value) =>
        _xSchedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Scheduler3(XSchedulerStatus value) => XSchedulerStatus(value);

    public TResult Match<TResult>(Func<XSchedulerStatus, TResult> onXSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetXSchedulerStatus(out var xSchedulerStatusValue) => onXSchedulerStatus(xSchedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Scheduler3)} holds no value.")
        };

    public void Match(Action<XSchedulerStatus> onXSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetXSchedulerStatus(out var xSchedulerStatusValue)) onXSchedulerStatus(xSchedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Scheduler3)} holds no value.");
    }
}

file sealed class Scheduler3Converter : JsonConverter<Scheduler3>
{
    public override Scheduler3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<XSchedulerStatus>(root, options, out var xSchedulerStatusValue))
        {
            return Scheduler3.XSchedulerStatus(xSchedulerStatusValue);
        }
        return Scheduler3.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Scheduler3 value, JsonSerializerOptions options)
    {
        if (value.TryGetXSchedulerStatus(out var xSchedulerStatusValue))
        {
            JsonSerializer.Serialize(writer, xSchedulerStatusValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Scheduler3)} contains no valid value to serialize.");
        }
    }
}
