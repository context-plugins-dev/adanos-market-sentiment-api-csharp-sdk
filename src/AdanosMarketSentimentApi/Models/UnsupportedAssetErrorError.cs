using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for unsupported v1 stock/crypto asset requests.
/// </summary>
public record UnsupportedAssetErrorError
{
    /// <summary>
    /// Structured unsupported asset details
    /// </summary>
    [JsonPropertyName("detail")]
    public required UnsupportedAssetErrorDetailVariantSpphqv Detail
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
