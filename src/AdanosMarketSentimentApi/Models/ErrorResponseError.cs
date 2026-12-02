using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Standard error response.
/// </summary>
public record ErrorResponseError
{
    /// <summary>
    /// Human-readable error message
    /// </summary>
    [JsonPropertyName("detail")]
    public required string Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
