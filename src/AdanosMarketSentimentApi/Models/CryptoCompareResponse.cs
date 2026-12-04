using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Comparison response for multiple crypto symbols.
/// </summary>
public record CryptoCompareResponse
{
    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonPropertyName("period_days")]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Requested tokens sorted by buzz_score descending
    /// </summary>
    [JsonPropertyName("tokens")]
    public required IReadOnlyList<CryptoCompareTokenItem> Tokens
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CryptoCompareResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PeriodDays.ValueEquals(other.PeriodDays)
            && Tokens.ValueEquals(other.Tokens)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PeriodDays);
        hash.AddValue(Tokens);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
