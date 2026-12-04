using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Buzz score for this date (0-100); null until the day is aggregated, while the activity fields are already filled
/// </summary>
[JsonConverter(typeof(BuzzScoreCryptoDailyTrendItemConverter))]
public record BuzzScoreCryptoDailyTrendItem
{
    private readonly Optional<double> _doubleValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private BuzzScoreCryptoDailyTrendItem(Optional<double> doubleValue, Optional<UnknownArm> unknownValue)
    {
        _doubleValue = doubleValue;
        _unknownValue = unknownValue;
    }

    public static BuzzScoreCryptoDailyTrendItem Double(double value) => new(Optional<double>.Some(value), default);

    internal static BuzzScoreCryptoDailyTrendItem Unknown(JsonElement value) =>
        new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDouble(out double value) => _doubleValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator BuzzScoreCryptoDailyTrendItem(double value) => Double(value);

    public TResult Match<TResult>(Func<double, TResult> onDouble, Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDouble(out var doubleValue) => onDouble(doubleValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(BuzzScoreCryptoDailyTrendItem)} holds no value.")
        };

    public void Match(Action<double> onDouble, Action<JsonElement> otherwise)
    {
        if (TryGetDouble(out var doubleValue)) onDouble(doubleValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(BuzzScoreCryptoDailyTrendItem)} holds no value.");
    }

    public virtual bool Equals(BuzzScoreCryptoDailyTrendItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDouble(out var value) => other.TryGetDouble(out var otherValue)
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

        if (TryGetDouble(out var doubleValue))
        {
            hash.Add(0);
            hash.AddValue(doubleValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(1);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class BuzzScoreCryptoDailyTrendItemConverter : JsonConverter<BuzzScoreCryptoDailyTrendItem>
{
    public override BuzzScoreCryptoDailyTrendItem Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<double>(root, options, out var doubleValue))
        {
            return BuzzScoreCryptoDailyTrendItem.Double(doubleValue);
        }
        return BuzzScoreCryptoDailyTrendItem.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        BuzzScoreCryptoDailyTrendItem value,
        JsonSerializerOptions options)
    {
        if (value.TryGetDouble(out var doubleValue))
        {
            JsonSerializer.Serialize(writer, doubleValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(BuzzScoreCryptoDailyTrendItem)} contains no valid value to serialize.");
        }
    }
}
