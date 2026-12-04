using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Search response for crypto assets.
/// </summary>
public record CryptoSearchResponse
{
    /// <summary>
    /// Original search query
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total number of matching assets before the limit is applied
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Fixed lookback window used for each summary block
    /// </summary>
    [JsonPropertyName("period_days")]
    [Minimum(1)]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Top matching crypto assets capped by the requested limit
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<CryptoSearchItem> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CryptoSearchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Query.ValueEquals(other.Query)
            && Count.ValueEquals(other.Count)
            && PeriodDays.ValueEquals(other.PeriodDays)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Query);
        hash.AddValue(Count);
        hash.AddValue(PeriodDays);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
