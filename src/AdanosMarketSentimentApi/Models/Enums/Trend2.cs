using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Trend2>))]
public sealed record Trend2 : OpenStringEnum<Trend2>
{
    private Trend2(string value) : base(value)
    {
    }

    public static readonly Trend2 Rising = new("rising");

    public static readonly Trend2 Falling = new("falling");

    public static readonly Trend2 Stable = new("stable");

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
