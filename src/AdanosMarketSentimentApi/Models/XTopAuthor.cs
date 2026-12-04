using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// X author contributor metrics for a stock detail response.
/// </summary>
public record XTopAuthor
{
    /// <summary>
    /// Public X/Twitter username
    /// </summary>
    [JsonPropertyName("author")]
    public required string Author
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tweet mentions by this author in the selected period
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Average sentiment score for this author's mentions in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreXTopAuthor? SentimentScore { get; init; }

    /// <summary>
    /// Contributor-level buzz score for this author in the selected period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreXTopAuthor? BuzzScore { get; init; }

    /// <summary>
    /// Deprecated alias for mentions. Use mentions instead.
    /// </summary>
    [JsonPropertyName("count")]
    [Minimum(0)]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
