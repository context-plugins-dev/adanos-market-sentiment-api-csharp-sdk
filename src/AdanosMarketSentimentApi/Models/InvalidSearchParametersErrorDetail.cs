using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Structured error detail for unsupported search query parameters.
/// </summary>
public record InvalidSearchParametersErrorDetail
{
    /// <summary>
    /// Error type identifier
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error { get; init; }

    /// <summary>
    /// Human-readable error message
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// Search query parameters that are not supported
    /// </summary>
    [JsonPropertyName("unsupported_parameters")]
    public required IReadOnlyList<string> UnsupportedParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
