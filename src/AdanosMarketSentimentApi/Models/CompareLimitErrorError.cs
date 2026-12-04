using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for compare item-count violations (HTTP 400).
/// </summary>
public record CompareLimitErrorError
{
    /// <summary>
    /// Structured error details
    /// </summary>
    [JsonPropertyName("detail")]
    public required CompareLimitErrorDetailVariantDbnxte Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
