using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Aggregated health counts
/// </summary>
public record RootHealthSummaryVariantVsjtzk
{
    /// <summary>
    /// Number of platform health checks
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Number of checks that reported healthy
    /// </summary>
    [JsonPropertyName("healthy")]
    public required int Healthy { get; init; }

    /// <summary>
    /// Number of checks that reported unhealthy or timed out
    /// </summary>
    [JsonPropertyName("unhealthy")]
    public required int Unhealthy { get; init; }

    /// <summary>
    /// Service identifiers that reported unhealthy or timed out
    /// </summary>
    [JsonPropertyName("unhealthy_services")]
    public required IReadOnlyList<string> UnhealthyServices
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RootHealthSummaryVariantVsjtzk? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Total.ValueEquals(other.Total)
            && Healthy.ValueEquals(other.Healthy)
            && Unhealthy.ValueEquals(other.Unhealthy)
            && UnhealthyServices.ValueEquals(other.UnhealthyServices)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Total);
        hash.AddValue(Healthy);
        hash.AddValue(Unhealthy);
        hash.AddValue(UnhealthyServices);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
