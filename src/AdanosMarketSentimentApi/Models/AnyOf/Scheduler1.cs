using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Scheduler status information
/// </summary>
[JsonConverter(typeof(Scheduler1Converter))]
public record Scheduler1
{
    private readonly Optional<SchedulerStatus> _schedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Scheduler1(Optional<SchedulerStatus> schedulerStatusValue, Optional<UnknownArm> unknownValue)
    {
        _schedulerStatusValue = schedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static Scheduler1 SchedulerStatus(SchedulerStatus value) =>
        new(Optional<SchedulerStatus>.Some(value), default);

    internal static Scheduler1 Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSchedulerStatus([NotNullWhen(true)] out SchedulerStatus? value) =>
        _schedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Scheduler1(SchedulerStatus value) => SchedulerStatus(value);

    public TResult Match<TResult>(Func<SchedulerStatus, TResult> onSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSchedulerStatus(out var schedulerStatusValue) => onSchedulerStatus(schedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Scheduler1)} holds no value.")
        };

    public void Match(Action<SchedulerStatus> onSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetSchedulerStatus(out var schedulerStatusValue)) onSchedulerStatus(schedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Scheduler1)} holds no value.");
    }
}

file sealed class Scheduler1Converter : JsonConverter<Scheduler1>
{
    public override Scheduler1 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SchedulerStatus>(root, options, out var schedulerStatusValue))
        {
            return Scheduler1.SchedulerStatus(schedulerStatusValue);
        }
        return Scheduler1.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Scheduler1 value, JsonSerializerOptions options)
    {
        if (value.TryGetSchedulerStatus(out var schedulerStatusValue))
        {
            JsonSerializer.Serialize(writer, schedulerStatusValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Scheduler1)} contains no valid value to serialize.");
        }
    }
}
