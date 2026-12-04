using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Comparison of multiple stocks in news.
/// </summary>
public record NewsCompareResponse
{
    /// <summary>
    /// Analysis period in days
    /// </summary>
    [JsonPropertyName("period_days")]
    public required int PeriodDays { get; init; }

    /// <summary>
    /// Stocks sorted by buzz_score descending
    /// </summary>
    [JsonPropertyName("stocks")]
    public required IReadOnlyList<NewsCompareStockItem> Stocks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsCompareResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PeriodDays.ValueEquals(other.PeriodDays)
            && Stocks.ValueEquals(other.Stocks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PeriodDays);
        hash.AddValue(Stocks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
