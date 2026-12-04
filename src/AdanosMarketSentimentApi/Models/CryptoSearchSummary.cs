using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Compact last-7-days summary attached to crypto search results.
/// </summary>
public record CryptoSearchSummary
{
    /// <summary>
    /// Attributed mentions in the last 7 UTC calendar days, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Buzz score over the last 7 UTC calendar days
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScoreCryptoSearchSummary BuzzScore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendNewsSearchSummary? Trend { get; init; }

    /// <summary>
    /// Average sentiment score over the last 7 UTC calendar days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreCryptoSearchSummary? SentimentScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
