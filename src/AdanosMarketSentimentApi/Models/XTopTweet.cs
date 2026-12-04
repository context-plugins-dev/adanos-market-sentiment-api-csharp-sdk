using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top tweet mention for a stock - highest engagement tweets.
/// </summary>
public record XTopTweet
{
    /// <summary>
    /// Clean tweet paragraph around the detected ticker mention (truncated to 280 chars for this view)
    /// </summary>
    [JsonPropertyName("text_snippet")]
    [MaxLength(280)]
    public required string TextSnippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sentiment score (-1 to +1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreXRawMentionItem? SentimentScore { get; init; }

    /// <summary>
    /// Sentiment label (positive/negative/neutral)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_label")]
    public SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi? SentimentLabel { get; init; }

    /// <summary>
    /// Number of likes
    /// </summary>
    [JsonPropertyName("likes")]
    [Minimum(0)]
    public required int Likes { get; init; }

    /// <summary>
    /// Number of retweets
    /// </summary>
    [JsonPropertyName("retweets")]
    [Minimum(0)]
    public required int Retweets { get; init; }

    /// <summary>
    /// Number of views
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("views")]
    public Views? Views { get; init; }

    /// <summary>
    /// Author username
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public AuthorXTopTweet? Author { get; init; }

    /// <summary>
    /// Tweet creation time (ISO 8601)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public CreatedAt? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
