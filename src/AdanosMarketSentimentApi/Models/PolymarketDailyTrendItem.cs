using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Daily trend item for stock detail endpoint.
/// </summary>
public record PolymarketDailyTrendItem
{
    /// <summary>
    /// Date in YYYY-MM-DD format
    /// </summary>
    [JsonPropertyName("date")]
    public required string Date
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trade count on this date
    /// </summary>
    [JsonPropertyName("trade_count")]
    public required int TradeCount { get; init; }

    /// <summary>
    /// Outcome-aware implied sentiment on this date; can come from orderbook evidence or legacy traded price evidence, null when no sentiment evidence exists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScorePolymarketDailyTrendItem? SentimentScore { get; init; }

    /// <summary>
    /// Buzz score on this date; null when neither a daily aggregate nor a live fallback could be computed for this date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScorePolymarketDailyTrendItem? BuzzScore { get; init; }

    /// <summary>
    /// Outcome-aware bullish market-direction percentage for this date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctPolymarketDailyTrendItem? BullishPct { get; init; }

    /// <summary>
    /// Outcome-aware bearish market-direction percentage for this date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctPolymarketDailyTrendItem? BearishPct { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
