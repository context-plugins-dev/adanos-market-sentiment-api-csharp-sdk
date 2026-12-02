using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Paginated raw Reddit crypto mentions for a single symbol.
/// </summary>
public record CryptoRawMentionsResponse
{
    /// <summary>
    /// Crypto symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    /// <summary>
    /// Lookback window used for the query
    /// </summary>
    [JsonPropertyName("period_days")]
    [Minimum(1)]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Total number of matching raw rows for the requested include_inherited filter before limit and offset are applied; only the requested page is returned
    /// </summary>
    [JsonPropertyName("count")]
    [Minimum(0)]
    public required int Count { get; init; }

    /// <summary>
    /// Raw mention rows ordered by newest first
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<CryptoRawMentionItem> Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
