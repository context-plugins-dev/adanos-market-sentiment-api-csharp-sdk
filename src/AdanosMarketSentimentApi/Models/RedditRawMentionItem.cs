using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Raw Reddit mention row for one ticker.
/// </summary>
public record RedditRawMentionItem
{
    /// <summary>
    /// Reddit post identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("post_id")]
    public PostId? PostId { get; init; }

    /// <summary>
    /// Reddit comment identifier when the mention comes from a comment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment_id")]
    public CommentId? CommentId { get; init; }

    /// <summary>
    /// Source subreddit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subreddit")]
    public Subreddit? Subreddit { get; init; }

    /// <summary>
    /// Public Reddit author name, if scraped
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public Author? Author { get; init; }

    /// <summary>
    /// Stored mention snippet (truncated at ingestion time)
    /// </summary>
    [JsonPropertyName("text_snippet")]
    public required string TextSnippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UTC timestamp of creation (ISO 8601)
    /// </summary>
    [JsonPropertyName("created_utc")]
    public required DateTimeOffset CreatedUtc { get; init; }

    /// <summary>
    /// Reddit score (upvotes) for this mention row
    /// </summary>
    [JsonPropertyName("upvotes")]
    public required int Upvotes { get; init; }

    /// <summary>
    /// Sentiment score (-1 to +1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore? SentimentScore { get; init; }

    /// <summary>
    /// Sentiment label (positive/negative/neutral)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_label")]
    public SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi? SentimentLabel { get; init; }

    /// <summary>
    /// Whether ticker context was inherited from the parent thread instead of directly mentioned
    /// </summary>
    [JsonPropertyName("is_inherited")]
    public required bool IsInherited { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
