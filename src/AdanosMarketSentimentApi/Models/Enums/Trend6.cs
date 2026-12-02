using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Activity momentum over the current 3 UTC days vs previous 3 UTC days, not price movement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Trend6>))]
public sealed record Trend6 : OpenStringEnum<Trend6>
{
    private Trend6(string value) : base(value)
    {
    }

    public static readonly Trend6 Rising = new("rising");

    public static readonly Trend6 Falling = new("falling");

    public static readonly Trend6 Stable = new("stable");

    public TResult Match<TResult>(Func<TResult> onRising,
        Func<TResult> onFalling,
        Func<TResult> onStable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rising => onRising(),
            _ when this == Falling => onFalling(),
            _ when this == Stable => onStable(),
            _ => otherwise(Value)
        };

    public void Match(Action onRising, Action onFalling, Action onStable, Action<string> otherwise)
    {
        if (this == Rising) onRising();
        else if (this == Falling) onFalling();
        else if (this == Stable) onStable();
        else otherwise(Value);
    }
}
