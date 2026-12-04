using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Daily trend datapoint for a crypto symbol.
/// </summary>
public record CryptoDailyTrendItem
{
    /// <summary>
    /// Date in YYYY-MM-DD format
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Attributed mention count for the day, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Average sentiment score for the day
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreCryptoDailyTrendItem? SentimentScore { get; init; }

    /// <summary>
    /// Buzz score for this date (0-100); null until the day is aggregated, while the activity fields are already filled
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buzz_score")]
    public BuzzScoreCryptoDailyTrendItem? BuzzScore { get; init; }

    /// <summary>
    /// Bullish mention percentage for the day, calculated from positive sentiment-classified mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctCryptoDailyTrendItem? BullishPct { get; init; }

    /// <summary>
    /// Bearish mention percentage for the day, calculated from negative sentiment-classified mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctCryptoDailyTrendItem? BearishPct { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
