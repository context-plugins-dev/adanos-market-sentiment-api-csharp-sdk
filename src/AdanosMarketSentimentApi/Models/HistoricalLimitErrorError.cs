using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for historical data limit exceeded (HTTP 403).
/// </summary>
public record HistoricalLimitErrorError
{
    /// <summary>
    /// Structured error details
    /// </summary>
    [JsonPropertyName("detail")]
    public required HistoricalLimitErrorDetail2 Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
