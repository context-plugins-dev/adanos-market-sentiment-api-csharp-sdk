using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Adanos three-class sentiment label, matching top_mentions payloads
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SentimentLabel>))]
public sealed record SentimentLabel : OpenStringEnum<SentimentLabel>
{
    private SentimentLabel(string value) : base(value)
    {
    }

    public static readonly SentimentLabel Positive = new("positive");

    public static readonly SentimentLabel Neutral = new("neutral");

    public static readonly SentimentLabel Negative = new("negative");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNeutral,
        Func<TResult> onNegative,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Neutral => onNeutral(),
            _ when this == Negative => onNegative(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNeutral, Action onNegative, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Neutral) onNeutral();
        else if (this == Negative) onNegative();
        else otherwise(Value);
    }
}
