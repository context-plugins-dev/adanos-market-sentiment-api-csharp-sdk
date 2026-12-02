using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models.AnyOf;

/// <summary>
/// Compact current Polymarket interpretation built from locally stored latest snapshot evidence. Does not duplicate top-level aggregate fields; concrete market evidence remains in <c>top_mentions</c>.
/// </summary>
[JsonConverter(typeof(PulseConverter))]
public record Pulse
{
    private readonly Optional<PolymarketTickerPulse> _polymarketTickerPulseValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Pulse(Optional<PolymarketTickerPulse> polymarketTickerPulseValue, Optional<UnknownArm> unknownValue)
    {
        _polymarketTickerPulseValue = polymarketTickerPulseValue;
        _unknownValue = unknownValue;
    }

    public static Pulse PolymarketTickerPulse(PolymarketTickerPulse value) =>
        new(Optional<PolymarketTickerPulse>.Some(value), default);

    internal static Pulse Unknown(JsonElement value) => new(default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPolymarketTickerPulse([NotNullWhen(true)] out PolymarketTickerPulse? value) =>
        _polymarketTickerPulseValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Pulse(PolymarketTickerPulse value) => PolymarketTickerPulse(value);

    public TResult Match<TResult>(Func<PolymarketTickerPulse, TResult> onPolymarketTickerPulse,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPolymarketTickerPulse(out var polymarketTickerPulseValue) => onPolymarketTickerPulse(
                polymarketTickerPulseValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Pulse)} holds no value.")
        };

    public void Match(Action<PolymarketTickerPulse> onPolymarketTickerPulse, Action<JsonElement> otherwise)
    {
        if (TryGetPolymarketTickerPulse(out var polymarketTickerPulseValue)) onPolymarketTickerPulse(
            polymarketTickerPulseValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Pulse)} holds no value.");
    }
}

file sealed class PulseConverter : JsonConverter<Pulse>
{
    public override Pulse Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PolymarketTickerPulse>(root, options, out var polymarketTickerPulseValue))
        {
            return Pulse.PolymarketTickerPulse(polymarketTickerPulseValue);
        }
        return Pulse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Pulse value, JsonSerializerOptions options)
    {
        if (value.TryGetPolymarketTickerPulse(out var polymarketTickerPulseValue))
        {
            JsonSerializer.Serialize(writer, polymarketTickerPulseValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Pulse)} contains no valid value to serialize.");
        }
    }
}
