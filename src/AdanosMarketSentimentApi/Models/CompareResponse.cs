using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Comparison of multiple stocks.
/// </summary>
public record CompareResponse
{
    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonPropertyName("period_days")]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Stocks sorted by buzz_score descending
    /// </summary>
    [JsonPropertyName("stocks")]
    public required IReadOnlyList<CompareStockItem> Stocks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
