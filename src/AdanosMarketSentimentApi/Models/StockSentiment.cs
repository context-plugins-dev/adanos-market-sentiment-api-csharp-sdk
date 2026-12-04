using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Detailed sentiment analysis for a specific stock ticker.
/// </summary>
public record StockSentiment
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Company name (null if unknown)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyNameTrendingStock? CompanyName { get; init; }

    /// <summary>
    /// Legacy v1 data-availability flag. <c>true</c> means this service has qualifying data for this asset/window. <c>false</c> means the asset is supported, but this service has no qualifying data for the requested window. Planned for removal in v2.
    /// </summary>
    [JsonPropertyName("found")]
    public required bool Found { get; init; }

    /// <summary>
    /// Buzz Score (0-100). Asymptotic scaling above 50.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreCompareStockItem? BuzzScore { get; init; }

    /// <summary>
    /// Total attributed mentions in the selected period, including inherited thread-context mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions")]
    public Mentions? Mentions { get; init; }

    /// <summary>
    /// Average sentiment score (-1 bearish to +1 bullish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreStockSentiment? SentimentScore { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("positive_count")]
    public PositiveCount? PositiveCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bearish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("negative_count")]
    public NegativeCount? NegativeCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct, bearish_pct and mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("neutral_count")]
    public NeutralCount? NeutralCount { get; init; }

    /// <summary>
    /// Total upvotes across attributed mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_upvotes")]
    public TotalUpvotes? TotalUpvotes { get; init; }

    /// <summary>
    /// Number of unique posts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_posts")]
    public UniquePosts? UniquePosts { get; init; }

    /// <summary>
    /// Number of subreddits with mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subreddit_count")]
    public SubredditCount? SubredditCount { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendNewsSearchSummary? Trend { get; init; }

    /// <summary>
    /// Percentage of bullish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctCompareStockItem? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctCompareStockItem? BearishPct { get; init; }

    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_days")]
    public PeriodDays? PeriodDays { get; init; }

    /// <summary>
    /// Top subreddits by attributed mention count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_subreddits")]
    public TopSubredditsAdanosMarketSentimentApiDocumentationRedditStocksApi? TopSubreddits { get; init; }

    /// <summary>
    /// Daily attributed mention breakdown for the selected period, with sentiment and buzz_score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_trend")]
    public DailyTrend? DailyTrend { get; init; }

    /// <summary>
    /// Top explicit mentions from the selected period, ranked by upvotes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_mentions")]
    public TopMentionsAdanosMarketSentimentApiDocumentationRedditStocksApi? TopMentions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
