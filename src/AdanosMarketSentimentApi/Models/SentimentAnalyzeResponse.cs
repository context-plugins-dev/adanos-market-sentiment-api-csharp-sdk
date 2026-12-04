using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Direct text sentiment analysis response.
/// </summary>
public record SentimentAnalyzeResponse
{
    /// <summary>
    /// Normalized input text that was analyzed
    /// </summary>
    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// -1.0 bearish to +1.0 bullish
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Adanos three-class sentiment label, matching top_mentions payloads
    /// </summary>
    [JsonPropertyName("sentiment_label")]
    public required SentimentLabel SentimentLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whitelisted finance sentiment engine components
    /// </summary>
    [JsonPropertyName("components")]
    public required SentimentComponentsSentimentAnalyzeResponse Components
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
