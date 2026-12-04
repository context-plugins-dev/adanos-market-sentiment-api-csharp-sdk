using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Polymarket health response.
/// </summary>
public record PolymarketHealthResponse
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
    [JsonPropertyName("service")]
    public required string Service
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// API version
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
    [Minimum(0)]
    public required int TotalMentions { get; init; }

    /// <summary>
    /// Distinct tickers observed in the most recent scrape cycle; returns 0 when scrape telemetry is unavailable.
    /// </summary>
    [JsonPropertyName("tickers_tracked")]
    [Minimum(0)]
    public required int TickersTracked { get; init; }

    /// <summary>
    /// Polymarket worker status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduler")]
    public Scheduler? Scheduler { get; init; }

    /// <summary>
    /// Error message when unhealthy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public Error? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
