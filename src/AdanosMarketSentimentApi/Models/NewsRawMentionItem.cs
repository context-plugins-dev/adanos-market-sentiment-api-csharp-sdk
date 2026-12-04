using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Raw news mention row for one stock ticker.
/// </summary>
public record NewsRawMentionItem
{
    /// <summary>
    /// Article identifier when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("article_id")]
    public ArticleId? ArticleId { get; init; }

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
    /// Article URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public Url? Url { get; init; }

    /// <summary>
    /// Article title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public Title? Title { get; init; }

    /// <summary>
    /// Article summary
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public Summary? Summary { get; init; }

    /// <summary>
    /// Stored article snippet (truncated at ingestion time)
    /// </summary>
    [JsonPropertyName("text_snippet")]
    public required string TextSnippet
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Public article author/byline when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("author")]
    public Author? Author { get; init; }

    /// <summary>
    /// ISO timestamp of creation when available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_utc")]
    public CreatedUtc? CreatedUtc { get; init; }

    /// <summary>
    /// Sentiment score (-1 to +1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreNewsRawMentionItem? SentimentScore { get; init; }

    /// <summary>
    /// Sentiment label (positive/negative/neutral)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_label")]
    public SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi? SentimentLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
