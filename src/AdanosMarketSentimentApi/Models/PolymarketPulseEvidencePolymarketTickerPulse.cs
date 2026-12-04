using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Compact non-duplicative quality summary for the pulse inputs
/// </summary>
public record PolymarketPulseEvidencePolymarketTickerPulse
{
    /// <summary>
    /// Share of current open snapshot markets with outcome-aware directional evidence
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("directional_coverage")]
    public DirectionalCoverage? DirectionalCoverage { get; init; }

    /// <summary>
    /// Share of current open snapshot markets with trades in the latest UTC day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traded_market_pct")]
    public TradedMarketPct? TradedMarketPct { get; init; }

    /// <summary>
    /// Share of current open snapshot markets without trades in the latest UTC day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zero_trade_market_pct")]
    public ZeroTradeMarketPct? ZeroTradeMarketPct { get; init; }

    /// <summary>
    /// Average YES-token spread across current open snapshot markets with bid/ask spread evidence
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_spread")]
    public AvgSpread? AvgSpread { get; init; }

    /// <summary>
    /// Latest stored snapshot timestamp used by the pulse read model
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_at")]
    public SnapshotAt? SnapshotAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
