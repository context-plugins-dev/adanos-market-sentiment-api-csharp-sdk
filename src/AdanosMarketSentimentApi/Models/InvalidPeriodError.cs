using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for invalid period requests (HTTP 422).
/// </summary>
public record InvalidPeriodError
{
    /// <summary>
    /// Structured error details
    /// </summary>
    [JsonPropertyName("detail")]
    public required InvalidPeriodErrorDetail1 Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
