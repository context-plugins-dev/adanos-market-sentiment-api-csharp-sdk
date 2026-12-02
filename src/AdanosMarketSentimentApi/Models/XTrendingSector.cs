using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending sector with aggregated buzz metrics from X/Twitter.
/// </summary>
public record XTrendingSector
{
    /// <summary>
    /// Aggregated Buzz Score (0-100) from X mentions
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore BuzzScore { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required Trend2 Trend { get; init; }

    /// <summary>
    /// Total tweet mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Number of unique tickers mentioned
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Exact distinct author breadth across the selected UTC period
    /// </summary>
    [JsonPropertyName("unique_authors")]
    public required int UniqueAuthors { get; init; }

    /// <summary>
    /// Weighted average sentiment (-1 bearish to +1 bullish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore5? SentimentScore { get; init; }

    /// <summary>
    /// Percentage of bullish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct1? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct1? BearishPct { get; init; }

    /// <summary>
    /// Total likes across all mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_upvotes")]
    public TotalUpvotes? TotalUpvotes { get; init; }

    /// <summary>
    /// Daily dimension buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values. Every slot describes only its UTC calendar day. The live final value describes today so far and can differ from period buzz_score. Closed historical windows end at <c>to</c>. Historical author breadth is rebuilt from daily author_distribution where available and may conservatively approximate exact cross-ticker author de-duplication.
    /// </summary>
    [JsonPropertyName("trend_history")]
    public required IReadOnlyList<double> TrendHistory { get; init; }

    /// <summary>
    /// Top 5 tickers by mention count in this dimension
    /// </summary>
    [JsonPropertyName("top_tickers")]
    [MaxLength(5)]
    public required IReadOnlyList<string> TopTickers { get; init; }

    /// <summary>
    /// Industry sector name
    /// </summary>
    [JsonPropertyName("sector")]
    public required string Sector { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
