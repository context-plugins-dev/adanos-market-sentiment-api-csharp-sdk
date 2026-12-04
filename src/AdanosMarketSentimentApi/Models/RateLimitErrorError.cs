using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for rate-limit exceeded responses.
/// </summary>
public record RateLimitErrorError
{
    /// <summary>
    /// Structured rate-limit details
    /// </summary>
    [JsonPropertyName("detail")]
    public required RateLimitErrorDetailVariantUmschp Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
