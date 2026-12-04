using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Detailed Polymarket data for a single stock.
/// </summary>
public record PolymarketStockDetailResponse
{
    /// <summary>
    /// Instrument Graph key: the company key for a stock (AAPL, BNY), the product key for an ETF (EWG)
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instrument Graph company name; the product name for an ETF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyNamePolymarketStockDetailResponse? CompanyName { get; init; }

    /// <summary>
    /// Legacy v1 data-availability flag. <c>true</c> means this service has qualifying data for this asset/window. <c>false</c> means the asset is supported, but this service has no qualifying data for the requested window. Planned for removal in v2.
    /// </summary>
    [JsonPropertyName("found")]
    public required bool Found { get; init; }

    /// <summary>
    /// Buzz score (0-100)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScore? BuzzScore { get; init; }

    /// <summary>
    /// Flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendPolymarketStockDetailResponse? Trend { get; init; }

    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_days")]
    public PeriodDaysAdanosMarketSentimentApiDocumentationPolymarketStocks? PeriodDays { get; init; }

    /// <summary>
    /// Trade count in period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_count")]
    public TradeCount? TradeCount { get; init; }

    /// <summary>
    /// Distinct markets that existed for ticker within the selected UTC window, counted by market-catalog lifetime overlap
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_count")]
    public MarketCount? MarketCount { get; init; }

    /// <summary>
    /// Number of currently open markets in the latest UTC-day snapshot for ticker; use this for live-only market breadth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("current_market_count")]
    public CurrentMarketCount? CurrentMarketCount { get; init; }

    /// <summary>
    /// Exact distinct union of observed proxy and explicit maker wallet hashes for the delivered scope and UTC window; null when retained wallet-level trades do not fully cover the window; not a complete market-wide participant census
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_traders")]
    public UniqueTraders? UniqueTraders { get; init; }

    /// <summary>
    /// Orderbook-aware implied sentiment; null when no directional sentiment evidence exists in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScorePolymarketStockDetailResponse? SentimentScore { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware bullish market count retained for v1 compatibility; prefer bullish_pct with trade_count and market_count for public analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("positive_count")]
    public PositiveCountAdanosMarketSentimentApiDocumentationPolymarketStocks? PositiveCount { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware bearish market count retained for v1 compatibility; prefer bearish_pct with trade_count and market_count for public analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("negative_count")]
    public NegativeCountAdanosMarketSentimentApiDocumentationPolymarketStocks? NegativeCount { get; init; }

    /// <summary>
    /// Deprecated. Outcome-aware neutral/unclassified market count retained for v1 compatibility; prefer bullish_pct, bearish_pct, trade_count and market_count for public analysis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neutral_count")]
    public NeutralCountAdanosMarketSentimentApiDocumentationPolymarketStocks? NeutralCount { get; init; }

    /// <summary>
    /// Outcome-aware bullish market percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct? BullishPct { get; init; }

    /// <summary>
    /// Outcome-aware bearish market percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct? BearishPct { get; init; }

    /// <summary>
    /// Windowed aggregated liquidity signal in USD over the selected period; not a current snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_liquidity")]
    public TotalLiquidity? TotalLiquidity { get; init; }

    /// <summary>
    /// Daily activity breakdown for the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_trend")]
    public DailyTrendAdanosMarketSentimentApiDocumentationPolymarketStocks? DailyTrend { get; init; }

    /// <summary>
    /// Top markets with an active/open snapshot during the retained snapshot portion of the selected UTC-day period for this ticker (including the current UTC day so far), capped at 10 and sorted as representative sentiment evidence: outcome-aware directional markets first, opposing signals kept visible when present, then trade count, with non-open markets de-prioritized and 24h volume and liquidity as tie-breakers. For windows longer than raw snapshot retention, ticker analytics still use daily aggregates, while this list is limited to retained market snapshots. Item prices and liquidity come from the selected in-period snapshot, not necessarily the current market state. <c>active</c> indicates whether the market is currently open, so historical in-period evidence can now have a non-open current state. <c>market_status</c> gives the compact current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_mentions")]
    public TopMentionsAdanosMarketSentimentApiDocumentationPolymarketStocks? TopMentions { get; init; }

    /// <summary>
    /// Compact current Polymarket interpretation built from locally stored latest snapshot evidence. Does not duplicate top-level aggregate fields; concrete market evidence remains in <c>top_mentions</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pulse")]
    public Pulse? Pulse { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
