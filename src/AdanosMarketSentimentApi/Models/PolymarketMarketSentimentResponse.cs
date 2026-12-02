using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Service-level Polymarket market sentiment across all tracked stocks.
/// </summary>
public record PolymarketMarketSentimentResponse
{
    /// <summary>
    /// Service-wide Polymarket heat score relative to the service's trailing 90-day baseline. Around 50 = normal activity, higher values = hotter-than-usual Polymarket activity.
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore8 BuzzScore { get; init; }

    /// <summary>
    /// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. Null when the selected window has no measurable Polymarket heat. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public Trend5? Trend { get; init; }

    /// <summary>
    /// Service-wide trade count in the selected period
    /// </summary>
    [JsonPropertyName("trade_count")]
    [Minimum(0)]
    public required int TradeCount { get; init; }

    /// <summary>
    /// Sum of ticker-level catalog lifetime-overlap market counts in the selected UTC window; not a cross-ticker global condition-id union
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
    /// Exact service-wide observed participant/proxy-wallet union in the selected period; null when retained wallet-level trades do not fully cover the requested window
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_traders")]
    public UniqueTraders4? UniqueTraders { get; init; }

    /// <summary>
    /// Windowed aggregated liquidity signal in USD over the selected period
    /// </summary>
    [JsonPropertyName("total_liquidity")]
    [Minimum(0.0)]
    public required double TotalLiquidity { get; init; }

    /// <summary>
    /// Number of tickers with market activity in the selected period
    /// </summary>
    [JsonPropertyName("active_tickers")]
    [Minimum(0)]
    public required int ActiveTickers { get; init; }

    /// <summary>
    /// Service-wide weighted orderbook-aware implied sentiment score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore8? SentimentScore { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware bullish market count retained for v1 compatibility; prefer bullish_pct with trade_count and market_count for public analysis.
    /// </summary>
    [JsonPropertyName("positive_count")]
    [Minimum(0)]
    public required int PositiveCount { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware bearish market count retained for v1 compatibility; prefer bearish_pct with trade_count and market_count for public analysis.
    /// </summary>
    [JsonPropertyName("negative_count")]
    [Minimum(0)]
    public required int NegativeCount { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware neutral/unclassified market count retained for v1 compatibility; prefer bullish_pct, bearish_pct, trade_count and market_count for public analysis.
    /// </summary>
    [JsonPropertyName("neutral_count")]
    [Minimum(0)]
    public required int NeutralCount { get; init; }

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
    /// Daily service-wide buzz scores (oldest→newest) using the same relative baseline calibration. Length = max(requested_days, 7) for successful requests; windows before platform availability return HTTP 422.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    /// <summary>
    /// Top 5 stocks of the selected period by buzz_score. trade_count and sentiment_score cover every day of the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drivers")]
    public IReadOnlyList<PolymarketMarketSentimentDriver>? Drivers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
