using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// FastAPI/Pydantic validation error item.
/// </summary>
public record ValidationError
{
    /// <summary>
    /// Location of the invalid input
    /// </summary>
    [JsonPropertyName("loc")]
    public required IReadOnlyList<Loc> Loc { get; init; }

    /// <summary>
    /// Validation failure message
    /// </summary>
    [JsonPropertyName("msg")]
    public required string Msg { get; init; }

    /// <summary>
    /// Validation error type
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
