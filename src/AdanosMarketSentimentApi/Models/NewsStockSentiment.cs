using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Detailed sentiment analysis for a specific stock ticker from news mentions.
/// </summary>
public record NewsStockSentiment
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
    /// Company or fund name from resolved instrument metadata or the Legacy reference (null if unavailable)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyNameNewsStockSentiment? CompanyName { get; init; }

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
    public BuzzScoreNewsCompareStockItem? BuzzScore { get; init; }

    /// <summary>
    /// Total mentions in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions")]
    public Mentions? Mentions { get; init; }

    /// <summary>
    /// Average sentiment score (-1 bearish to +1 bullish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreNewsStockSentiment? SentimentScore { get; init; }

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
    /// Number of sources with mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_count")]
    public SourceCount? SourceCount { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendNewsSearchSummary? Trend { get; init; }

    /// <summary>
    /// Percentage of bullish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctNewsCompareStockItem? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctNewsCompareStockItem? BearishPct { get; init; }

    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_days")]
    public PeriodDays? PeriodDays { get; init; }

    /// <summary>
    /// Top sources by mention count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_sources")]
    public TopSources? TopSources { get; init; }

    /// <summary>
    /// Daily mention breakdown for the selected period, with sentiment and buzz_score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_trend")]
    public DailyTrend? DailyTrend { get; init; }

    /// <summary>
    /// Top news mentions from the selected period, ranked by recency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_mentions")]
    public TopMentions? TopMentions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
