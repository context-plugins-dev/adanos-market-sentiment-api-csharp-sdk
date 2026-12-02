using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Enum;

namespace AdanosMarketSentimentApi.Models.Enums;

/// <summary>
/// Compact current market status derived from active, closed, accepting_orders and end_date
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketStatus>))]
public sealed record MarketStatus : OpenStringEnum<MarketStatus>
{
    private MarketStatus(string value) : base(value)
    {
    }

    public static readonly MarketStatus Tradable = new("tradable");

    public static readonly MarketStatus Open = new("open");

    public static readonly MarketStatus Resolved = new("resolved");

    public static readonly MarketStatus Inactive = new("inactive");

    public static readonly MarketStatus Expired = new("expired");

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
