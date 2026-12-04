using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Structured error detail for unsupported search query parameters.
/// </summary>
public record InvalidSearchParametersErrorDetail
{
    /// <summary>
    /// Error type identifier
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Human-readable error message
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Search query parameters that are not supported
    /// </summary>
    [JsonPropertyName("unsupported_parameters")]
    public required IReadOnlyList<string> UnsupportedParameters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvalidSearchParametersErrorDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Error.ValueEquals(other.Error)
            && Message.ValueEquals(other.Message)
            && UnsupportedParameters.ValueEquals(other.UnsupportedParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Error);
        hash.AddValue(Message);
        hash.AddValue(UnsupportedParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
