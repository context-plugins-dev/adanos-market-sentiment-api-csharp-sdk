using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// API health status.
/// </summary>
public record HealthResponse
{
    /// <summary>
    /// Current health status
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Service identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public Service? Service { get; init; }

    /// <summary>
    /// Service version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public VersionModel? Version { get; init; }

    /// <summary>
    /// Mentions observed in the most recent scrape cycle; returns 0 when scrape telemetry is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_mentions")]
    public int? TotalMentions { get; init; } = 0;

    /// <summary>
    /// Distinct tickers observed in the most recent scrape cycle; returns 0 when scrape telemetry is unavailable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickers_tracked")]
    public int? TickersTracked { get; init; } = 0;

    /// <summary>
    /// Scheduler status information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduler")]
    public SchedulerHealthResponse? Scheduler { get; init; }

    /// <summary>
    /// Error message if unhealthy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorHealthResponse? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
