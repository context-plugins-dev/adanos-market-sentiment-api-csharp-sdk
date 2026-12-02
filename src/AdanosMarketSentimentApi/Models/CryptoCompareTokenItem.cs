using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Individual crypto token in a compare response.
/// </summary>
public record CryptoCompareTokenItem
{
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public Name1? Name { get; init; }

    [JsonPropertyName("buzz_score")]
    public required BuzzScore5 BuzzScore { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today). Null when no qualifying data exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public Trend21? Trend { get; init; }

    /// <summary>
    /// Attributed mentions in the selected period, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Unique Reddit post count
    /// </summary>
    [JsonPropertyName("unique_posts")]
    public required int UniquePosts { get; init; }

    /// <summary>
    /// Unique subreddit count
    /// </summary>
    [JsonPropertyName("subreddit_count")]
    public required int SubredditCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore7? SentimentScore { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct2? BullishPct { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct2? BearishPct { get; init; }

    /// <summary>
    /// Net upvotes (Reddit score) across attributed mentions; negative when downvotes prevail
    /// </summary>
    [JsonPropertyName("total_upvotes")]
    public required int TotalUpvotes { get; init; }

    /// <summary>
    /// Daily buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values when data exists. Empty when no qualifying data exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
