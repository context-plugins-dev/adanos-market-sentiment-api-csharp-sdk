using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Direct text sentiment analysis request.
/// </summary>
public record SentimentAnalyzeRequest
{
    /// <summary>
    /// Financial or trading text to analyze.
    /// </summary>
    [JsonPropertyName("text")]
    [StringLength(2048, MinimumLength = 1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
