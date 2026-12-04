using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Scheduler status information.
/// </summary>
public record SchedulerStatus
{
    /// <summary>
    /// Whether data collection is running
    /// </summary>
    [JsonPropertyName("running")]
    public required bool Running { get; init; }

    /// <summary>
    /// ISO timestamp of last scrape (null if never run)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_scrape")]
    public LastScrapeSchedulerStatus? LastScrape { get; init; }

    /// <summary>
    /// Total number of scrapes performed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrape_count")]
    public int? ScrapeCount { get; init; } = 0;

    /// <summary>
    /// Total number of scrape errors/failures
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_count")]
    public int? ErrorCount { get; init; } = 0;

    /// <summary>
    /// Scrape success rate (0.0-1.0)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success_rate")]
    public SuccessRate? SuccessRate { get; init; }

    /// <summary>
    /// Additional status information, for example why collection is not running
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public NoteSchedulerStatus? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
