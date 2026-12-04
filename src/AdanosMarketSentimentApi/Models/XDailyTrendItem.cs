using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Daily trend data point for X/Twitter.
/// </summary>
public record XDailyTrendItem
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
    /// Number of tweet mentions on this date
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Average sentiment score for the day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreXDailyTrendItem? SentimentScore { get; init; }

    /// <summary>
    /// Buzz score for this date (0-100); null until the day is aggregated, while the activity fields are already filled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreXDailyTrendItem? BuzzScore { get; init; }

    /// <summary>
    /// Bullish tweet percentage for this date, calculated from positive sentiment-classified tweets
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctXDailyTrendItem? BullishPct { get; init; }

    /// <summary>
    /// Bearish tweet percentage for this date, calculated from negative sentiment-classified tweets
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctXDailyTrendItem? BearishPct { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
