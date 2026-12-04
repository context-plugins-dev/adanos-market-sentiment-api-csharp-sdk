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
[JsonConverter(typeof(SchedulerHealthResponseConverter))]
public record SchedulerHealthResponse
{
    private readonly Optional<SchedulerStatus> _schedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SchedulerHealthResponse(Optional<SchedulerStatus> schedulerStatusValue, Optional<UnknownArm> unknownValue)
    {
        _schedulerStatusValue = schedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static SchedulerHealthResponse SchedulerStatus(SchedulerStatus value) =>
        new(Optional<SchedulerStatus>.Some(value), default);

    internal static SchedulerHealthResponse Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetSchedulerStatus([NotNullWhen(true)] out SchedulerStatus? value) =>
        _schedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SchedulerHealthResponse(SchedulerStatus value) => SchedulerStatus(value);

    public TResult Match<TResult>(Func<SchedulerStatus, TResult> onSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSchedulerStatus(out var schedulerStatusValue) => onSchedulerStatus(schedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SchedulerHealthResponse)} holds no value.")
        };

    public void Match(Action<SchedulerStatus> onSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetSchedulerStatus(out var schedulerStatusValue)) onSchedulerStatus(schedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SchedulerHealthResponse)} holds no value.");
    }

    public virtual bool Equals(SchedulerHealthResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetSchedulerStatus(out var value) => other.TryGetSchedulerStatus(out var otherValue)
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

        if (TryGetSchedulerStatus(out var schedulerStatusValue))
        {
            hash.Add(0);
            hash.AddValue(schedulerStatusValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SchedulerHealthResponseConverter : JsonConverter<SchedulerHealthResponse>
{
    public override SchedulerHealthResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<SchedulerStatus>(root, options, out var schedulerStatusValue))
        {
            return SchedulerHealthResponse.SchedulerStatus(schedulerStatusValue);
        }
        return SchedulerHealthResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, SchedulerHealthResponse value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(SchedulerHealthResponse)} contains no valid value to serialize.");
        }
    }
}
