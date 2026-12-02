using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// High-level crypto dataset statistics.
/// </summary>
public record CryptoStatsResponse
{
    /// <summary>
    /// All-time number of stored Reddit Crypto mentions
    /// </summary>
    [JsonPropertyName("total_mentions")]
    public required int TotalMentions { get; init; }

    [JsonPropertyName("unique_tokens")]
    public required int UniqueTokens { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions_today")]
    public int? MentionsToday { get; init; } = 0;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_tokens_today")]
    public int? UniqueTokensToday { get; init; } = 0;

    [JsonPropertyName("supported_tokens")]
    public required int SupportedTokens { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
