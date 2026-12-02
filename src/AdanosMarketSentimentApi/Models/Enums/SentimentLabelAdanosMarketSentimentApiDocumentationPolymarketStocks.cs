using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>))]
public sealed record SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks : OpenStringEnum<SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks>
{
    private SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks(string value) : base(value)
    {
    }

    public static readonly SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks Positive = new(
        "positive");

    public static readonly SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks Negative = new(
        "negative");

    public static readonly SentimentLabelAdanosMarketSentimentApiDocumentationPolymarketStocks Neutral = new("neutral");

    public TResult Match<TResult>(Func<TResult> onPositive,
        Func<TResult> onNegative,
        Func<TResult> onNeutral,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Positive => onPositive(),
            _ when this == Negative => onNegative(),
            _ when this == Neutral => onNeutral(),
            _ => otherwise(Value)
        };

    public void Match(Action onPositive, Action onNegative, Action onNeutral, Action<string> otherwise)
    {
        if (this == Positive) onPositive();
        else if (this == Negative) onNegative();
        else if (this == Neutral) onNeutral();
        else otherwise(Value);
    }
}
