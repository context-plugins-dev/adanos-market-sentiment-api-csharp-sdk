using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top mention by upvotes.
/// </summary>
public record TopMention
{
    /// <summary>
    /// Clean Reddit paragraph around the detected ticker mention (up to 500 chars)
    /// </summary>
    [JsonPropertyName("text_snippet")]
    public required string TextSnippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sentiment score (-1 to +1)
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Sentiment label (positive/negative/neutral)
    /// </summary>
    [JsonPropertyName("sentiment_label")]
    public required string SentimentLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of upvotes
    /// </summary>
    [JsonPropertyName("upvotes")]
    public required int Upvotes { get; init; }

    /// <summary>
    /// Source subreddit
    /// </summary>
    [JsonPropertyName("subreddit")]
    public required string Subreddit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC timestamp of creation (ISO 8601)
    /// </summary>
    [JsonPropertyName("created_utc")]
    public required DateTimeOffset CreatedUtc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
