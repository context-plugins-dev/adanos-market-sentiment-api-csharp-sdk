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
[JsonConverter(typeof(SchedulerXHealthResponseConverter))]
public record SchedulerXHealthResponse
{
    private readonly Optional<XSchedulerStatus> _xSchedulerStatusValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private SchedulerXHealthResponse(Optional<XSchedulerStatus> xSchedulerStatusValue,
        Optional<UnknownArm> unknownValue)
    {
        _xSchedulerStatusValue = xSchedulerStatusValue;
        _unknownValue = unknownValue;
    }

    public static SchedulerXHealthResponse XSchedulerStatus(XSchedulerStatus value) =>
        new(Optional<XSchedulerStatus>.Some(value), default);

    internal static SchedulerXHealthResponse Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetXSchedulerStatus([NotNullWhen(true)] out XSchedulerStatus? value) =>
        _xSchedulerStatusValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator SchedulerXHealthResponse(XSchedulerStatus value) => XSchedulerStatus(value);

    public TResult Match<TResult>(Func<XSchedulerStatus, TResult> onXSchedulerStatus,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetXSchedulerStatus(out var xSchedulerStatusValue) => onXSchedulerStatus(xSchedulerStatusValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(SchedulerXHealthResponse)} holds no value.")
        };

    public void Match(Action<XSchedulerStatus> onXSchedulerStatus, Action<JsonElement> otherwise)
    {
        if (TryGetXSchedulerStatus(out var xSchedulerStatusValue)) onXSchedulerStatus(xSchedulerStatusValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(SchedulerXHealthResponse)} holds no value.");
    }

    public virtual bool Equals(SchedulerXHealthResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetXSchedulerStatus(out var value) => other.TryGetXSchedulerStatus(out var otherValue)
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

        if (TryGetXSchedulerStatus(out var xSchedulerStatusValue))
        {
            hash.Add(0);
            hash.AddValue(xSchedulerStatusValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class SchedulerXHealthResponseConverter : JsonConverter<SchedulerXHealthResponse>
{
    public override SchedulerXHealthResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<XSchedulerStatus>(root, options, out var xSchedulerStatusValue))
        {
            return SchedulerXHealthResponse.XSchedulerStatus(xSchedulerStatusValue);
        }
        return SchedulerXHealthResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, SchedulerXHealthResponse value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(SchedulerXHealthResponse)} contains no valid value to serialize.");
        }
    }
}
