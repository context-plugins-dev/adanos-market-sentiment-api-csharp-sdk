using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Polymarket data collection status.
/// </summary>
public record PolymarketSchedulerStatus
{
    /// <summary>
    /// Whether data collection is running
    /// </summary>
    [JsonPropertyName("running")]
    public required bool Running { get; init; }

    /// <summary>
    /// ISO timestamp of last scrape
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_scrape")]
    public LastScrape? LastScrape { get; init; }

    /// <summary>
    /// Total scrape cycles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrape_count")]
    public int? ScrapeCount { get; init; } = 0;

    /// <summary>
    /// Total failed cycles
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_count")]
    public int? ErrorCount { get; init; } = 0;

    /// <summary>
    /// Success ratio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success_rate")]
    public double? SuccessRate { get; init; } = 0d;

    /// <summary>
    /// Additional worker status note
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public Note? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
