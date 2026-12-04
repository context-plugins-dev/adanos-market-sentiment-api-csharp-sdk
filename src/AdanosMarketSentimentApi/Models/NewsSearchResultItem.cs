using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Individual news search result item.
/// </summary>
public record NewsSearchResultItem
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Company name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Asset type (Stock, ETF, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeNewsSearchResultItem? Type { get; init; }

    /// <summary>
    /// Stock exchange (NYSE, NASDAQ, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exchange")]
    public Exchange? Exchange { get; init; }

    /// <summary>
    /// Industry sector
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sector")]
    public Sector? Sector { get; init; }

    /// <summary>
    /// Country of headquarters
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public Country? Country { get; init; }

    /// <summary>
    /// Configured News graph matching terms, including terms with no mentions in the summary window; article acceptance also depends on worker safety and context checks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aliases")]
    public IReadOnlyList<string>? Aliases { get; init; }

    /// <summary>
    /// Last-7-days news summary for this asset
    /// </summary>
    [JsonPropertyName("summary")]
    public required NewsSearchSummaryNewsSearchResultItem Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsSearchResultItem? other)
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
