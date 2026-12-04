using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Detailed X/Twitter data for a single stock, in the same format as the Reddit API.
/// </summary>
public record XStockDetailResponse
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
    /// Company name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyName? CompanyName { get; init; }

    /// <summary>
    /// Legacy v1 data-availability flag. <c>true</c> means this service has qualifying data for this asset/window. <c>false</c> means the asset is supported, but this service has no qualifying data for the requested window. Planned for removal in v2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("found")]
    public bool? Found { get; init; } = true;

    /// <summary>
    /// Buzz score (0-100) from tweet activity, including author diversity (null if not found)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreXStockDetailResponse? BuzzScore { get; init; }

    /// <summary>
    /// Total tweet mentions within the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions")]
    public Mentions? Mentions { get; init; }

    /// <summary>
    /// Average sentiment score from tweet analysis (-1 to +1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore? SentimentScore { get; init; }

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
    /// Total likes across all tweet mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_upvotes")]
    public TotalUpvotesXStockDetailResponse? TotalUpvotes { get; init; }

    /// <summary>
    /// Number of unique tweets (distinct tweet_id)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tweets")]
    public UniqueTweets? UniqueTweets { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendXStockDetailResponse? Trend { get; init; }

    /// <summary>
    /// Percentage of bullish tweet mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish tweet mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct? BearishPct { get; init; }

    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_days")]
    public PeriodDays? PeriodDays { get; init; }

    /// <summary>
    /// Daily mention breakdown for the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_trend")]
    public DailyTrendAdanosMarketSentimentApiDocumentationXTwitterStocks? DailyTrend { get; init; }

    /// <summary>
    /// Top tweets from the selected period, ranked by engagement (likes + retweets)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_tweets")]
    public TopTweets? TopTweets { get; init; }

    /// <summary>
    /// Top X authors in the selected period with mentions, sentiment_score, buzz_score and deprecated count alias
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_authors")]
    public TopAuthors? TopAuthors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
