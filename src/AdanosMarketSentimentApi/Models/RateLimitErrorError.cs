using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for rate-limit exceeded responses.
/// </summary>
public record RateLimitErrorError
{
    /// <summary>
    /// Structured rate-limit details
    /// </summary>
    [JsonPropertyName("detail")]
    public required RateLimitErrorDetail2 Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
