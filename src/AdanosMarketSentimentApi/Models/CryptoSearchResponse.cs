using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Search response for crypto assets.
/// </summary>
public record CryptoSearchResponse
{
    /// <summary>
    /// Original search query
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query { get; init; }

    /// <summary>
    /// Total number of matching assets before the limit is applied
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Fixed lookback window used for each summary block
    /// </summary>
    [JsonPropertyName("period_days")]
    [Minimum(1)]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Top matching crypto assets capped by the requested limit
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<CryptoSearchItem> Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
