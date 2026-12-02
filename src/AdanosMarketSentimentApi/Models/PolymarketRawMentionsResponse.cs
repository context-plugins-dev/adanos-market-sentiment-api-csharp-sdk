using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Paginated raw Polymarket snapshot rows for a single stock ticker.
/// </summary>
public record PolymarketRawMentionsResponse
{
    /// <summary>
    /// Instrument Graph key: the company key for a stock (AAPL, BNY), the product key for an ETF (EWG)
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Lookback window used for the query
    /// </summary>
    [JsonPropertyName("period_days")]
    [Minimum(1)]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Total number of matching raw rows before limit and offset are applied; only the requested page is returned
    /// </summary>
    [JsonPropertyName("count")]
    [Minimum(0)]
    public required int Count { get; init; }

    /// <summary>
    /// Raw market snapshot rows ordered by newest first
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<PolymarketRawMentionItem> Results { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
