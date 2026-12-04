using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Activity momentum over the current 3 UTC days vs previous 3 UTC days, not price movement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrendXTrendingStock>))]
public sealed class TrendXTrendingStock : OpenStringEnum<TrendXTrendingStock>
{
    private TrendXTrendingStock(string value) : base(value)
    {
    }

    public static readonly TrendXTrendingStock Rising = new("rising");

    public static readonly TrendXTrendingStock Falling = new("falling");

    public static readonly TrendXTrendingStock Stable = new("stable");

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
