using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Compact interpretation layer for current ticker-level Polymarket data.
/// </summary>
public record PolymarketTickerPulse
{
    /// <summary>
    /// Current compact Polymarket interpretation for this ticker
    /// </summary>
    [JsonPropertyName("mood")]
    public required Mood Mood { get; init; }

    /// <summary>
    /// Interpretation confidence capped by coverage, trade breadth, spread, liquidity and recency
    /// </summary>
    [JsonPropertyName("confidence")]
    [Minimum(0.0)]
    [Maximum(100.0)]
    public required double Confidence { get; init; }

    /// <summary>
    /// True when current evidence is insufficient for a strong directional interpretation
    /// </summary>
    [JsonPropertyName("thin_data")]
    public required bool ThinData { get; init; }

    /// <summary>
    /// Stable machine-readable reason codes explaining the pulse interpretation
    /// </summary>
    [JsonPropertyName("why")]
    [MinLength(1)]
    [MaxLength(4)]
    public required IReadOnlyList<string> Why { get; init; }

    /// <summary>
    /// Stable machine-readable data quality, freshness and tradability warnings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string>? Warnings { get; init; }

    /// <summary>
    /// Compact non-duplicative quality summary for the pulse inputs
    /// </summary>
    [JsonPropertyName("evidence")]
    public required PolymarketPulseEvidence2 Evidence { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
