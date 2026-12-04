using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Resolved inclusive UTC end date
/// </summary>
[JsonConverter(typeof(PeriodToConverter))]
public record PeriodTo
{
    private readonly Optional<DateTimeOffset> _dateValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private PeriodTo(Optional<DateTimeOffset> dateValue, Optional<UnknownArm> unknownValue)
    {
        _dateValue = dateValue;
        _unknownValue = unknownValue;
    }

    public static PeriodTo Date(DateTimeOffset value) => new(Optional<DateTimeOffset>.Some(value), default);

    internal static PeriodTo Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDate(out DateTimeOffset value) => _dateValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator PeriodTo(DateTimeOffset value) => Date(value);

    public TResult Match<TResult>(Func<DateTimeOffset, TResult> onDate, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDate(out var dateValue) => onDate(dateValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(PeriodTo)} holds no value.")
        };

    public void Match(Action<DateTimeOffset> onDate, Action<JsonElement> otherwise)
    {
        if (TryGetDate(out var dateValue)) onDate(dateValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(PeriodTo)} holds no value.");
    }

    public virtual bool Equals(PeriodTo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDate(out var value) => other.TryGetDate(out var otherValue)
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

        if (TryGetDate(out var dateValue))
        {
            hash.Add(0);
            hash.AddValue(dateValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class PeriodToConverter : JsonConverter<PeriodTo>
{
    public override PeriodTo Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DateTimeOffset>(root, options, out var dateValue))
        {
            return PeriodTo.Date(dateValue);
        }
        return PeriodTo.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, PeriodTo value, JsonSerializerOptions options)
    {
        if (value.TryGetDate(out var dateValue))
        {
            JsonSerializer.Serialize(writer, dateValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(PeriodTo)} contains no valid value to serialize.");
        }
    }
}
