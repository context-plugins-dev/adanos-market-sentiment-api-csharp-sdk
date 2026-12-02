using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Polymarket worker status
/// </summary>
[JsonConverter(typeof(SchedulerConverter))]
public record Scheduler
{
    private readonly Optional<PolymarketSchedulerStatus> _polymarketSchedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Scheduler(Optional<PolymarketSchedulerStatus> polymarketSchedulerStatusValue,
        Optional<UnknownArm> unknownValue)
    {
        _polymarketSchedulerStatusValue = polymarketSchedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static Scheduler PolymarketSchedulerStatus(PolymarketSchedulerStatus value) =>
        new(Optional<PolymarketSchedulerStatus>.Some(value), default);

    internal static Scheduler Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPolymarketSchedulerStatus([NotNullWhen(true)] out PolymarketSchedulerStatus? value) =>
        _polymarketSchedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Scheduler(PolymarketSchedulerStatus value) => PolymarketSchedulerStatus(value);

    public TResult Match<TResult>(Func<PolymarketSchedulerStatus, TResult> onPolymarketSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPolymarketSchedulerStatus(
                out var polymarketSchedulerStatusValue) => onPolymarketSchedulerStatus(polymarketSchedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Scheduler)} holds no value.")
        };

    public void Match(Action<PolymarketSchedulerStatus> onPolymarketSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetPolymarketSchedulerStatus(out var polymarketSchedulerStatusValue)) onPolymarketSchedulerStatus(
            polymarketSchedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Scheduler)} holds no value.");
    }
}

file sealed class SchedulerConverter : JsonConverter<Scheduler>
{
    public override Scheduler Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PolymarketSchedulerStatus>(
            root,
            options,
            out var polymarketSchedulerStatusValue))
        {
            return Scheduler.PolymarketSchedulerStatus(polymarketSchedulerStatusValue);
        }
        return Scheduler.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Scheduler value, JsonSerializerOptions options)
    {
        if (value.TryGetPolymarketSchedulerStatus(out var polymarketSchedulerStatusValue))
        {
            JsonSerializer.Serialize(writer, polymarketSchedulerStatusValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Scheduler)} contains no valid value to serialize.");
        }
    }
}
