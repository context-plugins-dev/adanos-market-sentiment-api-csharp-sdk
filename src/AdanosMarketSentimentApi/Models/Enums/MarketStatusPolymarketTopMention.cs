using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Compact market status for this representative item; snapshot-backed rows use current state, historical daily examples use stored representative state
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketStatusPolymarketTopMention>))]
public sealed class MarketStatusPolymarketTopMention : OpenStringEnum<MarketStatusPolymarketTopMention>
{
    private MarketStatusPolymarketTopMention(string value) : base(value)
    {
    }

    public static readonly MarketStatusPolymarketTopMention Tradable = new("tradable");

    public static readonly MarketStatusPolymarketTopMention Open = new("open");

    public static readonly MarketStatusPolymarketTopMention Resolved = new("resolved");

    public static readonly MarketStatusPolymarketTopMention Inactive = new("inactive");

    public static readonly MarketStatusPolymarketTopMention Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onTradable,
        Func<TResult> onOpen,
        Func<TResult> onResolved,
        Func<TResult> onInactive,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tradable => onTradable(),
            _ when this == Open => onOpen(),
            _ when this == Resolved => onResolved(),
            _ when this == Inactive => onInactive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onTradable,
        Action onOpen,
        Action onResolved,
        Action onInactive,
        Action onExpired,
        Action<string> otherwise)
    {
        if (this == Tradable) onTradable();
        else if (this == Open) onOpen();
        else if (this == Resolved) onResolved();
        else if (this == Inactive) onInactive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
