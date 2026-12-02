using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Root API health status aggregated across platforms.
/// </summary>
public record RootHealthResponseError
{
    /// <summary>
    /// Aggregated root health status
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status { get; init; }

    /// <summary>
    /// Root service identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; } = "adanos-api";

    /// <summary>
    /// Service version
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <summary>
    /// Aggregated health counts
    /// </summary>
    [JsonPropertyName("summary")]
    public required RootHealthSummary2 Summary { get; init; }

    /// <summary>
    /// Per-platform health payloads keyed by service identifier
    /// </summary>
    [JsonPropertyName("services")]
    public required IReadOnlyDictionary<string, object> Services { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
