using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Current compact Polymarket interpretation for this ticker
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Mood>))]
public sealed record Mood : OpenStringEnum<Mood>
{
    private Mood(string value) : base(value)
    {
    }

    public static readonly Mood Bullish = new("bullish");

    public static readonly Mood Bearish = new("bearish");

    public static readonly Mood Mixed = new("mixed");

    public static readonly Mood EventDriven = new("event_driven");

    public static readonly Mood Illiquid = new("illiquid");

    public static readonly Mood Unclear = new("unclear");

    public TResult Match<TResult>(Func<TResult> onBullish,
        Func<TResult> onBearish,
        Func<TResult> onMixed,
        Func<TResult> onEventDriven,
        Func<TResult> onIlliquid,
        Func<TResult> onUnclear,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bullish => onBullish(),
            _ when this == Bearish => onBearish(),
            _ when this == Mixed => onMixed(),
            _ when this == EventDriven => onEventDriven(),
            _ when this == Illiquid => onIlliquid(),
            _ when this == Unclear => onUnclear(),
            _ => otherwise(Value)
        };

    public void Match(Action onBullish,
        Action onBearish,
        Action onMixed,
        Action onEventDriven,
        Action onIlliquid,
        Action onUnclear,
        Action<string> otherwise)
    {
        if (this == Bullish) onBullish();
        else if (this == Bearish) onBearish();
        else if (this == Mixed) onMixed();
        else if (this == EventDriven) onEventDriven();
        else if (this == Illiquid) onIlliquid();
        else if (this == Unclear) onUnclear();
        else otherwise(Value);
    }
}
