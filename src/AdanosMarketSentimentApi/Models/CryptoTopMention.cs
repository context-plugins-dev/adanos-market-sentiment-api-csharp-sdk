using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top Reddit mention ordered by engagement.
/// </summary>
public record CryptoTopMention
{
    /// <summary>
    /// Mention text snippet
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreCryptoRawMentionItem? SentimentScore { get; init; }

    /// <summary>
    /// Sentiment label
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_label")]
    public SentimentLabelAdanosMarketSentimentApiDocumentationNewsStocksApi? SentimentLabel { get; init; }

    /// <summary>
    /// Upvote count
    /// </summary>
    [JsonPropertyName("upvotes")]
    public required int Upvotes { get; init; }

    /// <summary>
    /// Source subreddit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subreddit")]
    public Subreddit? Subreddit { get; init; }

    /// <summary>
    /// UTC timestamp of creation (ISO 8601)
    /// </summary>
    [JsonPropertyName("created_utc")]
    public required DateTimeOffset CreatedUtc { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
