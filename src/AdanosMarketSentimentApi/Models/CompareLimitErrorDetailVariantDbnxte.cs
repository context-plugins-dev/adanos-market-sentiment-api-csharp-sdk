using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Structured error details
/// </summary>
public record CompareLimitErrorDetailVariantDbnxte
{
    /// <summary>
    /// Machine-readable error code
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable error message
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Maximum accepted compare items
    /// </summary>
    [JsonPropertyName("max_items")]
    public required int MaxItems { get; init; }

    /// <summary>
    /// Compared item type, such as ticker or symbol
    /// </summary>
    [JsonPropertyName("item_name")]
    public required string ItemName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
