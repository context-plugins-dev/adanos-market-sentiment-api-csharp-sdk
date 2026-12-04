using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Last-7-days Polymarket summary for this asset
/// </summary>
public record PolymarketSearchSummaryPolymarketSearchResultItem
{
    /// <summary>
    /// Trade count in the last 7 UTC calendar days
    /// </summary>
    [JsonPropertyName("trade_count")]
    [Minimum(0)]
    public required int TradeCount { get; init; }

    /// <summary>
    /// Buzz score over the last 7 UTC calendar days
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScorePolymarketSearchSummary BuzzScore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendPolymarketStockDetailResponse? Trend { get; init; }

    /// <summary>
    /// Orderbook-aware implied sentiment over the last 7 UTC calendar days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScorePolymarketSearchSummary? SentimentScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
