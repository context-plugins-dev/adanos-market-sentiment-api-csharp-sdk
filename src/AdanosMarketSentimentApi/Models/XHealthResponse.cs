using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// X/Twitter service health status - aligned with Reddit health response.
/// </summary>
public record XHealthResponse
{
    /// <summary>
    /// Current health status (healthy/unhealthy)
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
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current API version
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mentions observed in the most recent scrape cycle; returns 0 when scrape telemetry is unavailable.
    /// </summary>
    [JsonPropertyName("total_mentions")]
    public required int TotalMentions { get; init; }

    /// <summary>
    /// Distinct tickers observed in the most recent scrape cycle; returns 0 when scrape telemetry is unavailable.
    /// </summary>
    [JsonPropertyName("tickers_tracked")]
    public required int TickersTracked { get; init; }

    /// <summary>
    /// Data collection status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduler")]
    public SchedulerXHealthResponse? Scheduler { get; init; }

    /// <summary>
    /// Error message if unhealthy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorHealthResponse? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
