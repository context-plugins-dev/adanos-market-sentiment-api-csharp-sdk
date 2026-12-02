using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending country on Polymarket.
/// </summary>
public record PolymarketTrendingCountry
{
    /// <summary>
    /// Aggregated activity/flow buzz score using trades, volume, breadth, liquidity and participation
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore7 BuzzScore { get; init; }

    /// <summary>
    /// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required Trend3 Trend { get; init; }

    /// <summary>
    /// Total trade count in period
    /// </summary>
    [JsonPropertyName("trade_count")]
    [Minimum(0)]
    public required int TradeCount { get; init; }

    /// <summary>
    /// Sum of ticker-level catalog lifetime-overlap market counts in the selected UTC window for this dimension; not a cross-ticker condition-id union
    /// </summary>
    [JsonPropertyName("market_count")]
    [Minimum(0)]
    public required int MarketCount { get; init; }

    /// <summary>
    /// Sum of ticker-level currently open markets in the latest UTC-day snapshot; use this for live-only market breadth
    /// </summary>
    [JsonPropertyName("current_market_count")]
    [Minimum(0)]
    public required int CurrentMarketCount { get; init; }

    /// <summary>
    /// Unique tickers in dimension
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    [Minimum(0)]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Exact distinct union of observed proxy and explicit maker wallet hashes for the dimension and UTC window; null when retained wallet-level trades do not fully cover the window
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_traders")]
    public UniqueTraders3? UniqueTraders { get; init; }

    /// <summary>
    /// Weighted implied sentiment; null when no underlying trades exist in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore7? SentimentScore { get; init; }

    /// <summary>
    /// Outcome-aware bullish market percentage
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Outcome-aware bearish market percentage
    /// </summary>
    [JsonPropertyName("bearish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BearishPct { get; init; }

    /// <summary>
    /// Windowed aggregated liquidity signal in USD over the selected period; not a current snapshot
    /// </summary>
    [JsonPropertyName("total_liquidity")]
    [Minimum(0.0)]
    public required double TotalLiquidity { get; init; }

    /// <summary>
    /// Daily dimension buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values. Every slot describes only its UTC calendar day. The live final value describes today so far and can differ from period buzz_score. Closed historical windows end at <c>to</c>.
    /// </summary>
    [JsonPropertyName("trend_history")]
    public required IReadOnlyList<double> TrendHistory { get; init; }

    /// <summary>
    /// Top 5 tickers by trade_count
    /// </summary>
    [JsonPropertyName("top_tickers")]
    [MaxLength(5)]
    public required IReadOnlyList<string> TopTickers { get; init; }

    /// <summary>
    /// Country name
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
