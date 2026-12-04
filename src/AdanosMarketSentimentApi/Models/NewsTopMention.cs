using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top mention item from news.
/// </summary>
public record NewsTopMention
{
    /// <summary>
    /// Excerpt from the mention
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
    /// Source publication identifier
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO timestamp of creation
    /// </summary>
    [JsonPropertyName("created_utc")]
    public required string CreatedUtc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
