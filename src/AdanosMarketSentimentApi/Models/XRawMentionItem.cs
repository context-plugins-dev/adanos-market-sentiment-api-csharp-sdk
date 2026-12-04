using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Raw tweet mention row for one stock ticker.
/// </summary>
public record XRawMentionItem
{
    /// <summary>
    /// Tweet identifier
    /// </summary>
    [JsonPropertyName("tweet_id")]
    public required string TweetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public X/Twitter username, if scraped
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public Author? Author { get; init; }

    /// <summary>
    /// Tweet text snippet
    /// </summary>
    [JsonPropertyName("text_snippet")]
    [MaxLength(280)]
    public required string TextSnippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tweet creation time in UTC (ISO 8601) when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_utc")]
    public CreatedUtc? CreatedUtc { get; init; }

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
    /// Whether this row comes from a reply tweet
    /// </summary>
    [JsonPropertyName("is_reply")]
    public required bool IsReply { get; init; }

    /// <summary>
    /// Parent tweet identifier for replies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent_tweet_id")]
    public ParentTweetId? ParentTweetId { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
