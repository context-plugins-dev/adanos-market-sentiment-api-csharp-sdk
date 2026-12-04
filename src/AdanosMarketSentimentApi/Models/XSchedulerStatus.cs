using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// X/Twitter data collection status.
/// </summary>
public record XSchedulerStatus
{
    /// <summary>
    /// Whether data collection is running (reported within the last 90 minutes)
    /// </summary>
    [JsonPropertyName("running")]
    public required bool Running { get; init; }

    /// <summary>
    /// ISO timestamp of last completed scrape cycle
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_scrape")]
    public LastScrapeXSchedulerStatus? LastScrape { get; init; }

    /// <summary>
    /// Total completed scrape cycles since worker start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrape_count")]
    public int? ScrapeCount { get; init; } = 0;

    /// <summary>
    /// Total failed scrape cycles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_count")]
    public int? ErrorCount { get; init; } = 0;

    /// <summary>
    /// Success rate (success_count / scrape_count)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success_rate")]
    public double? SuccessRate { get; init; } = 0d;

    /// <summary>
    /// Additional status info (e.g., worker crash warning)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public NoteXSchedulerStatus? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
