using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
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
    public required IReadOnlyList<Loc> Loc
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Validation failure message
    /// </summary>
    [JsonPropertyName("msg")]
    public required string Msg
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Validation error type
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidationError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Loc.ValueEquals(other.Loc)
            && Msg.ValueEquals(other.Msg)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Loc);
        hash.AddValue(Msg);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
