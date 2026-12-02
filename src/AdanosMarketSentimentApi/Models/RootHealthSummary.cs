using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Aggregated root health summary.
/// </summary>
public record RootHealthSummary
{
    /// <summary>
    /// Number of platform health checks
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Number of checks that reported healthy
    /// </summary>
    [JsonPropertyName("healthy")]
    public required int Healthy { get; init; }

    /// <summary>
    /// Number of checks that reported unhealthy or timed out
    /// </summary>
    [JsonPropertyName("unhealthy")]
    public required int Unhealthy { get; init; }

    /// <summary>
    /// Service identifiers that reported unhealthy or timed out
    /// </summary>
    [JsonPropertyName("unhealthy_services")]
    public required IReadOnlyList<string> UnhealthyServices { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
