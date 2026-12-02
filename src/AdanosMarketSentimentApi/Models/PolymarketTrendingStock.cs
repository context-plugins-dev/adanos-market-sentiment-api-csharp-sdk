using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending stock from Polymarket in Reddit/X-compatible shape.
/// </summary>
public record PolymarketTrendingStock
{
    /// <summary>
    /// Instrument Graph key: the company key for a stock (AAPL, BNY), the product key for an ETF (EWG)
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Instrument Graph company name; the product name for an ETF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyName1? CompanyName { get; init; }

    /// <summary>
    /// Polymarket activity/flow discovery score (0-100); not directional sentiment
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore6 BuzzScore { get; init; }

    /// <summary>
    /// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required Trend3 Trend { get; init; }

    /// <summary>
    /// Trade count in selected period
    /// </summary>
    [JsonPropertyName("trade_count")]
    [Minimum(0)]
    public required int TradeCount { get; init; }

    /// <summary>
    /// Distinct markets that existed for ticker within the selected UTC window, counted by market-catalog lifetime overlap
    /// </summary>
    [JsonPropertyName("market_count")]
    [Minimum(0)]
    public required int MarketCount { get; init; }

    /// <summary>
    /// Number of currently open markets in the latest UTC-day snapshot for ticker; use this for live-only market breadth
    /// </summary>
    [JsonPropertyName("current_market_count")]
    [Minimum(0)]
    public required int CurrentMarketCount { get; init; }

    /// <summary>
    /// Exact distinct union of observed proxy and explicit maker wallet hashes for the delivered scope and UTC window; null when retained wallet-level trades do not fully cover the window; not a complete market-wide participant census
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_traders")]
    public UniqueTraders? UniqueTraders { get; init; }

    /// <summary>
    /// Orderbook-aware implied sentiment (-1 to +1); null when no directional sentiment evidence exists in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore6? SentimentScore { get; init; }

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
    /// Recent buzz history (oldest→newest). Length follows the resolved period, with a minimum of 7 values. Closed historical windows end at <c>to</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
