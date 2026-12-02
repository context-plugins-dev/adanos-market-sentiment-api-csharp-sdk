using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Error response for invalid search query parameters.
/// </summary>
public record InvalidSearchParametersError
{
    /// <summary>
    /// Structured search-parameter error or normalized-query validation message
    /// </summary>
    [JsonPropertyName("detail")]
    public required DetailAdanosMarketSentimentApiDocumentationNewsStocksApi Detail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
