using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Response for compare endpoint.
/// </summary>
public record PolymarketCompareResponse
{
    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonPropertyName("period_days")]
    [Minimum(1)]
    [Maximum(365)]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Stocks sorted by buzz_score descending
    /// </summary>
    [JsonPropertyName("stocks")]
    public required IReadOnlyList<PolymarketCompareStockItem> Stocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
