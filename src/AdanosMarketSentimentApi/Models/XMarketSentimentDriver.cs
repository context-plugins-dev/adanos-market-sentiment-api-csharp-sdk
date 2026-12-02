using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Top asset contributing to the service-level X market sentiment.
/// </summary>
public record XMarketSentimentDriver
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Tweet mentions in the selected period
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Asset buzz score in the selected period
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore1 BuzzScore { get; init; }

    /// <summary>
    /// Average tweet sentiment score for this asset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore1? SentimentScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
