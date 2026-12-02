using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Single search result for crypto reference data.
/// </summary>
public record CryptoSearchItem
{
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_rank")]
    public MarketCapRank? MarketCapRank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_usd")]
    public MarketCapUsd? MarketCapUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// Last-7-days Reddit summary for this asset
    /// </summary>
    [JsonPropertyName("summary")]
    public required CryptoSearchSummary2 Summary { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
