using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for compare item-count violations (HTTP 400).
/// </summary>
public record CompareLimitErrorError
{
    /// <summary>
    /// Structured error details
    /// </summary>
    [JsonPropertyName("detail")]
    public required CompareLimitErrorDetail1 Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
