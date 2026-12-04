using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Subreddit contributor metrics for a crypto detail response.
/// </summary>
public record CryptoSubredditCount
{
    /// <summary>
    /// Subreddit name
    /// </summary>
    [JsonPropertyName("subreddit")]
    public required string Subreddit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Attributed mentions in this subreddit
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Average sentiment score for this subreddit in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreCryptoSubredditCount? SentimentScore { get; init; }

    /// <summary>
    /// Contributor-level buzz score for this subreddit in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreCryptoSubredditCount? BuzzScore { get; init; }

    /// <summary>
    /// Deprecated alias for mentions. Use mentions instead.
    /// </summary>
    [JsonPropertyName("count")]
    [Minimum(0)]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
