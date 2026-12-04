using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Single search result for crypto reference data.
/// </summary>
public record CryptoSearchItem
{
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_rank")]
    public MarketCapRank? MarketCapRank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("market_cap_usd")]
    public MarketCapUsd? MarketCapUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// Last-7-days Reddit summary for this asset
    /// </summary>
    [JsonPropertyName("summary")]
    public required CryptoSearchSummaryCryptoSearchItem Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CryptoSearchItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Symbol.ValueEquals(other.Symbol)
            && Name.ValueEquals(other.Name)
            && MarketCapRank.ValueEquals(other.MarketCapRank)
            && MarketCapUsd.ValueEquals(other.MarketCapUsd)
            && Aliases.ValueEquals(other.Aliases)
            && Summary.ValueEquals(other.Summary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Symbol);
        hash.AddValue(Name);
        hash.AddValue(MarketCapRank);
        hash.AddValue(MarketCapUsd);
        hash.AddValue(Aliases);
        hash.AddValue(Summary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
