using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Service statistics.
/// </summary>
public record RedditStatsResponse
{
    /// <summary>
    /// All-time number of stored Reddit stock mentions
    /// </summary>
    [JsonPropertyName("total_mentions")]
    public required int TotalMentions { get; init; }

    /// <summary>
    /// Number of unique tickers with mentions
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Stock mention rows created since today's UTC midnight, including posts, comments and inherited thread-context mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions_today")]
    public int? MentionsToday { get; init; } = 0;

    /// <summary>
    /// Unique tickers (detected using case-sensitive, uppercase-only patterns) including posts, comments and inherited thread-context mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tickers_today")]
    public int? UniqueTickersToday { get; init; } = 0;

    /// <summary>
    /// Number of supported stock tickers
    /// </summary>
    [JsonPropertyName("supported_tickers")]
    public required int SupportedTickers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
