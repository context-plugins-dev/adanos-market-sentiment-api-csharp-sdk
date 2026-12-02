using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Service-level Reddit market sentiment across all tracked stocks.
/// </summary>
public record RedditMarketSentimentResponse
{
    /// <summary>
    /// Service-wide Reddit heat score relative to the service's trailing 90-day baseline. Around 50 = normal activity, higher values = hotter-than-usual service activity.
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore1 BuzzScore { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public Trend2AdanosFinanceSentimentApi? Trend { get; init; }

    /// <summary>
    /// Total Reddit mentions across the selected period, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Exact distinct Reddit post count across the selected UTC period
    /// </summary>
    [JsonPropertyName("unique_posts")]
    [Minimum(0)]
    public required int UniquePosts { get; init; }

    /// <summary>
    /// Distinct subreddits contributing in the selected period
    /// </summary>
    [JsonPropertyName("subreddit_count")]
    [Minimum(0)]
    public required int SubredditCount { get; init; }

    /// <summary>
    /// Total upvotes across attributed mentions in the selected period
    /// </summary>
    [JsonPropertyName("total_upvotes")]
    [Minimum(0)]
    public required int TotalUpvotes { get; init; }

    /// <summary>
    /// Number of tickers with qualifying attributed Reddit activity in the selected period
    /// </summary>
    [JsonPropertyName("active_tickers")]
    [Minimum(0)]
    public required int ActiveTickers { get; init; }

    /// <summary>
    /// Service-wide average sentiment score across all qualifying mentions in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore2? SentimentScore { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("positive_count")]
    [Minimum(0)]
    public required int PositiveCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bearish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("negative_count")]
    [Minimum(0)]
    public required int NegativeCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct, bearish_pct and mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("neutral_count")]
    [Minimum(0)]
    public required int NeutralCount { get; init; }

    /// <summary>
    /// Bullish mention percentage
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Bearish mention percentage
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
    /// Top 5 stocks of the selected period by buzz_score. mentions and sentiment_score cover every day of the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drivers")]
    public IReadOnlyList<RedditMarketSentimentDriver>? Drivers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
