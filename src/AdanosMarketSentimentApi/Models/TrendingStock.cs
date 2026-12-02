using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending stock with buzz metrics from Reddit.
/// </summary>
public record TrendingStock
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Company name (null if unknown)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyName1? CompanyName { get; init; }

    /// <summary>
    /// Buzz Score (0-100). Asymptotic scaling above 50.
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
    /// Number of unique posts
    /// </summary>
    [JsonPropertyName("unique_posts")]
    public required int UniquePosts { get; init; }

    /// <summary>
    /// Number of subreddits with mentions
    /// </summary>
    [JsonPropertyName("subreddit_count")]
    public required int SubredditCount { get; init; }

    /// <summary>
    /// Average sentiment score (-1 bearish to +1 bullish)
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Percentage of bullish mentions
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish mentions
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
    /// Daily buzz scores (oldest→newest). Length follows the resolved period, with a minimum of 7 values. Values 0-100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
