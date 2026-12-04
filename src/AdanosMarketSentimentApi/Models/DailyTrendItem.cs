using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Daily trend data point.
/// </summary>
public record DailyTrendItem
{
    /// <summary>
    /// Date in YYYY-MM-DD format
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Attributed mention count for this date, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Average sentiment score for this date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreDailyTrendItem? SentimentScore { get; init; }

    /// <summary>
    /// Buzz score for this date (0-100); null until the day is aggregated, while the activity fields are already filled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreDailyTrendItem? BuzzScore { get; init; }

    /// <summary>
    /// Bullish mention percentage for this date, calculated from positive sentiment-classified mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct? BullishPct { get; init; }

    /// <summary>
    /// Bearish mention percentage for this date, calculated from negative sentiment-classified mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct? BearishPct { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
