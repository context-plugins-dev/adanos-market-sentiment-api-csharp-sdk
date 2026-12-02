using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending sector with aggregated buzz metrics from Reddit.
/// </summary>
public record TrendingSector
{
    /// <summary>
    /// Aggregated Buzz Score (0-100)
    /// </summary>
    [JsonPropertyName("buzz_score")]
    [Minimum(0.0)]
    [Maximum(100.0)]
    public required double BuzzScore { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required Trend4 Trend { get; init; }

    /// <summary>
    /// Total attributed mentions, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Number of unique tickers mentioned
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Number of subreddits with mentions
    /// </summary>
    [JsonPropertyName("subreddit_count")]
    public required int SubredditCount { get; init; }

    /// <summary>
    /// Weighted average sentiment (-1 bearish to +1 bullish)
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Percentage of sentiment-labeled mentions that are bullish
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Percentage of sentiment-labeled mentions that are bearish
    /// </summary>
    [JsonPropertyName("bearish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BearishPct { get; init; }

    /// <summary>
    /// Total upvotes across attributed mentions
    /// </summary>
    [JsonPropertyName("total_upvotes")]
    public required int TotalUpvotes { get; init; }

    /// <summary>
    /// Daily dimension buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values. Every slot describes only its UTC calendar day. The live final value describes today so far and can differ from period buzz_score. Closed historical windows end at <c>to</c>.
    /// </summary>
    [JsonPropertyName("trend_history")]
    public required IReadOnlyList<double> TrendHistory { get; init; }

    /// <summary>
    /// Top 5 tickers by mentions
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
