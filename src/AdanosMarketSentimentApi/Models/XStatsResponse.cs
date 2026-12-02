using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// X/Twitter service statistics.
/// </summary>
public record XStatsResponse
{
    /// <summary>
    /// All-time number of stored X mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_mentions")]
    public int? TotalMentions { get; init; } = 0;

    /// <summary>
    /// Number of unique tickers with X mentions in the database
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tickers")]
    public int? UniqueTickers { get; init; } = 0;

    /// <summary>
    /// X mention rows created since today's UTC midnight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions_today")]
    public int? MentionsToday { get; init; } = 0;

    /// <summary>
    /// Unique tickers with X mentions since today's UTC midnight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tickers_today")]
    public int? UniqueTickersToday { get; init; } = 0;

    /// <summary>
    /// Number of supported stock tickers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supported_tickers")]
    public int? SupportedTickers { get; init; } = 0;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
