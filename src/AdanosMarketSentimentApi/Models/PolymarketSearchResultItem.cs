using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Individual Polymarket search result item.
/// </summary>
public record PolymarketSearchResultItem
{
    /// <summary>
    /// Instrument Graph key: the company key for a stock (AAPL, BNY), the product key for an ETF (EWG); the key every Polymarket endpoint accepts
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instrument Graph company name; the product name for an ETF
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Instrument Graph asset type: Stock or ETF
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeNewsSearchResultItem? Type { get; init; }

    /// <summary>
    /// Exchange of the key's primary listing
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchange")]
    public Exchange? Exchange { get; init; }

    /// <summary>
    /// Issuer sector; null for ETFs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sector")]
    public Sector? Sector { get; init; }

    /// <summary>
    /// Issuer country, else the primary listing's country
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public Country? Country { get; init; }

    /// <summary>
    /// Instrument Graph names and listing symbols the company is matched by
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// Last-7-days Polymarket summary for this asset
    /// </summary>
    [JsonPropertyName("summary")]
    public required PolymarketSearchSummaryPolymarketSearchResultItem Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PolymarketSearchResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && Exchange.ValueEquals(other.Exchange)
            && Sector.ValueEquals(other.Sector)
            && Country.ValueEquals(other.Country)
            && Aliases.ValueEquals(other.Aliases)
            && Summary.ValueEquals(other.Summary)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(Exchange);
        hash.AddValue(Sector);
        hash.AddValue(Country);
        hash.AddValue(Aliases);
        hash.AddValue(Summary);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
