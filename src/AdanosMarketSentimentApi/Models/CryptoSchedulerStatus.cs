using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Reddit Crypto data collection status.
/// </summary>
public record CryptoSchedulerStatus
{
    /// <summary>
    /// Whether data collection is running
    /// </summary>
    [JsonPropertyName("running")]
    public required bool Running { get; init; }

    /// <summary>
    /// Last scrape timestamp
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_scrape")]
    public LastScrapeCryptoSchedulerStatus? LastScrape { get; init; }

    /// <summary>
    /// Total scrapes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scrape_count")]
    public int? ScrapeCount { get; init; } = 0;

    /// <summary>
    /// Total failed scrapes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_count")]
    public int? ErrorCount { get; init; } = 0;

    /// <summary>
    /// Success ratio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success_rate")]
    public SuccessRateCryptoSchedulerStatus? SuccessRate { get; init; }

    /// <summary>
    /// Timed-out collection attempts since the last successful reset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timed_out_scrape_threads")]
    public int? TimedOutScrapeThreads { get; init; } = 0;

    /// <summary>
    /// Additional status information
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public NoteCryptoSchedulerStatus? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
