using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// News service statistics.
/// </summary>
public record NewsStatsResponse
{
    /// <summary>
    /// All-time number of stored news stock mentions
    /// </summary>
    [JsonPropertyName("total_mentions")]
    public required int TotalMentions { get; init; }

    /// <summary>
    /// Number of unique tickers with news mentions
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// News mention rows created since today's UTC midnight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions_today")]
    public int? MentionsToday { get; init; } = 0;

    /// <summary>
    /// Unique tickers with news mention rows since today's UTC midnight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tickers_today")]
    public int? UniqueTickersToday { get; init; } = 0;

    /// <summary>
    /// Number of supported public tickers in the News reference catalog
    /// </summary>
    [JsonPropertyName("supported_tickers")]
    public required int SupportedTickers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
