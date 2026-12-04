using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Raw Polymarket market snapshot row for one stock ticker.
/// </summary>
public record PolymarketRawMentionItem
{
    /// <summary>
    /// Polymarket condition ID
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket event ID
    /// </summary>
    [JsonPropertyName("event_id")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Polymarket market slug
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_slug")]
    public MarketSlug? MarketSlug { get; init; }

    /// <summary>
    /// Market question/title
    /// </summary>
    [JsonPropertyName("question")]
    public required string Question
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Derived market type (<c>up_down</c>, <c>close_above</c>, <c>hit_target</c>, <c>earnings</c> or <c>other</c>)
    /// </summary>
    [JsonPropertyName("market_type")]
    public required string MarketType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Extracted strike price when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strike_price")]
    public StrikePrice? StrikePrice { get; init; }

    /// <summary>
    /// YES price from this snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("yes_price")]
    public YesPrice? YesPrice { get; init; }

    /// <summary>
    /// NO price from this snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("no_price")]
    public NoPrice? NoPrice { get; init; }

    /// <summary>
    /// Stock reference price attached during scrape when needed for range-ladder classification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_price")]
    public ReferencePrice? ReferencePrice { get; init; }

    /// <summary>
    /// Timestamp for <c>reference_price</c> when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_price_timestamp")]
    public ReferencePriceTimestamp? ReferencePriceTimestamp { get; init; }

    /// <summary>
    /// Market liquidity in USD at snapshot time
    /// </summary>
    [JsonPropertyName("liquidity")]
    [Minimum(0.0)]
    public required double Liquidity { get; init; }

    /// <summary>
    /// Rolling 24h market volume in USD at snapshot time
    /// </summary>
    [JsonPropertyName("volume_24h")]
    [Minimum(0.0)]
    public required double Volume24H { get; init; }

    /// <summary>
    /// UTC-day trade count observed for this market snapshot
    /// </summary>
    [JsonPropertyName("trade_count")]
    [Minimum(0)]
    public required int TradeCount { get; init; }

    /// <summary>
    /// UTC-day Polymarket BUY trades for this snapshot; activity counter, not bullishness
    /// </summary>
    [JsonPropertyName("buy_trades")]
    [Minimum(0)]
    public required int BuyTrades { get; init; }

    /// <summary>
    /// UTC-day Polymarket SELL trades for this snapshot; activity counter, not bearishness
    /// </summary>
    [JsonPropertyName("sell_trades")]
    [Minimum(0)]
    public required int SellTrades { get; init; }

    /// <summary>
    /// UTC-day observed participant/proxy-wallet counter for this market snapshot
    /// </summary>
    [JsonPropertyName("unique_traders")]
    [Minimum(0)]
    public required int UniqueTraders { get; init; }

    /// <summary>
    /// Outcome-aware market price sentiment for this snapshot; prefers orderbook midpoint when available, falls back to YES/NO price and is null when direction or evidence is unavailable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore? SentimentScore { get; init; }

    /// <summary>
    /// Classification derived from <c>sentiment_score</c>: positive=bullish, negative=bearish, neutral=flat; null when <c>sentiment_score</c> is null
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_label")]
    public SentimentLabelPolymarketRawMentionItem? SentimentLabel { get; init; }

    /// <summary>
    /// Market end timestamp when available. Unlike summary <c>top_mentions</c>, raw rows preserve the full timestamp from the stored snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public EndDate? EndDate { get; init; }

    /// <summary>
    /// Whether the market is currently open; false for closed or ended markets
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    /// <summary>
    /// Compact current market status derived from active, closed, accepting_orders and end_date
    /// </summary>
    [JsonPropertyName("market_status")]
    public required MarketStatus MarketStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Snapshot fetch timestamp
    /// </summary>
    [JsonPropertyName("fetched_at")]
    public required DateTimeOffset FetchedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
