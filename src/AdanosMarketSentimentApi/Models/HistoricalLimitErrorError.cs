using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for historical data limit exceeded (HTTP 403).
/// </summary>
public record HistoricalLimitErrorError
{
    /// <summary>
    /// Structured error details
    /// </summary>
    [JsonPropertyName("detail")]
    public required HistoricalLimitErrorDetailVariantZalbkw Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
