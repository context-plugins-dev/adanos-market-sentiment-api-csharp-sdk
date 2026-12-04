using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Root API health status aggregated across platforms.
/// </summary>
public record RootHealthResponseError
{
    /// <summary>
    /// Aggregated root health status
    /// </summary>
    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Root service identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; } = "adanos-api";

    /// <summary>
    /// Service version
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Aggregated health counts
    /// </summary>
    [JsonPropertyName("summary")]
    public required RootHealthSummaryVariantVsjtzk Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-platform health payloads keyed by service identifier
    /// </summary>
    [JsonPropertyName("services")]
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>> Services
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RootHealthResponseError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Service.ValueEquals(other.Service)
            && Version.ValueEquals(other.Version)
            && Summary.ValueEquals(other.Summary)
            && Services.ValueEquals(other.Services)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Service);
        hash.AddValue(Version);
        hash.AddValue(Summary);
        hash.AddValue(Services);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
