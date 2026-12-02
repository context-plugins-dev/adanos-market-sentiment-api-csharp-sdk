using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// AI-generated trend explanation for a stock.
/// </summary>
public record StockExplanationResponse
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Company name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyName2? CompanyName { get; init; }

    /// <summary>
    /// AI-generated explanation of why this stock is trending
    /// </summary>
    [JsonPropertyName("explanation")]
    public required string Explanation { get; init; }

    /// <summary>
    /// Whether the explanation was served from cache
    /// </summary>
    [JsonPropertyName("cached")]
    public required bool Cached { get; init; }

    /// <summary>
    /// Timezone-aware UTC ISO timestamp when explanation was generated
    /// </summary>
    [JsonPropertyName("generated_at")]
    public required string GeneratedAt { get; init; }

    /// <summary>
    /// LLM model used for generation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public Model? Model { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
