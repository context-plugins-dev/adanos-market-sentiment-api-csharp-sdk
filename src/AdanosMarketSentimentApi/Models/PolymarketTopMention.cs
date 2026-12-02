using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top Polymarket market for a ticker with current open/closed state.
/// </summary>
public record PolymarketTopMention
{
    /// <summary>
    /// Polymarket condition ID
    /// </summary>
    [JsonPropertyName("condition_id")]
    public required string ConditionId { get; init; }

    /// <summary>
    /// Market question/title
    /// </summary>
    [JsonPropertyName("question")]
    public required string Question { get; init; }

    /// <summary>
    /// Derived market type
    /// </summary>
    [JsonPropertyName("market_type")]
    public required string MarketType { get; init; }

    /// <summary>
    /// UTC-day trade count from the selected in-period snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_count")]
    public TradeCount1? TradeCount { get; init; }

    /// <summary>
    /// Outcome-aware market price sentiment for the selected in-period snapshot; prefers orderbook midpoint when available, falls back to YES/NO price and returns neutral 0.0 when direction is unclassified
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Market-level activity buzz score for this selected in-period snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScore3? BuzzScore { get; init; }

    /// <summary>
    /// YES price from the selected in-period snapshot; not necessarily live
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("yes_price")]
    public YesPrice1? YesPrice { get; init; }

    /// <summary>
    /// NO price from the selected in-period snapshot; not necessarily live
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("no_price")]
    public NoPrice1? NoPrice { get; init; }

    /// <summary>
    /// Selected in-period snapshot liquidity in USD; not necessarily live
    /// </summary>
    [JsonPropertyName("liquidity")]
    [Minimum(0.0)]
    public required double Liquidity { get; init; }

    /// <summary>
    /// Selected in-period snapshot rolling 24h volume in USD; not necessarily live
    /// </summary>
    [JsonPropertyName("volume_24h")]
    [Minimum(0.0)]
    public required double Volume24H { get; init; }

    /// <summary>
    /// Market end date (ISO)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end_date")]
    public EndDate1? EndDate { get; init; }

    /// <summary>
    /// Whether the representative market state is open; snapshot-backed rows use current state, historical daily examples use stored representative state
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    /// <summary>
    /// Compact market status for this representative item; snapshot-backed rows use current state, historical daily examples use stored representative state
    /// </summary>
    [JsonPropertyName("market_status")]
    public required MarketStatus1 MarketStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
