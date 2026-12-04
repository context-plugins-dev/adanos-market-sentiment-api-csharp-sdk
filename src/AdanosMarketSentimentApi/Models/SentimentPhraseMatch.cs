using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Whitelisted directional finance phrase metadata.
/// </summary>
public record SentimentPhraseMatch
{
    /// <summary>
    /// Matched finance phrase
    /// </summary>
    [JsonPropertyName("phrase")]
    public required string Phrase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Internal phrase sentiment score
    /// </summary>
    [JsonPropertyName("score")]
    public required double Score { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
