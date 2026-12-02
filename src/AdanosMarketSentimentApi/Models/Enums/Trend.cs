using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Trend>))]
public sealed record Trend : OpenStringEnum<Trend>
{
    private Trend(string value) : base(value)
    {
    }

    public static readonly Trend Rising = new("rising");

    public static readonly Trend Falling = new("falling");

    public static readonly Trend Stable = new("stable");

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
