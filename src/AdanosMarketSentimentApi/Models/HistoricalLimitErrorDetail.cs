using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Structured error detail for historical data limit exceeded.
/// </summary>
public record HistoricalLimitErrorDetail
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
    /// Number of days requested
    /// </summary>
    [JsonPropertyName("requested_days")]
    public required int RequestedDays { get; init; }

    /// <summary>
    /// Quantity checked against the account tier limit
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enforced_quantity")]
    public EnforcedQuantity? EnforcedQuantity { get; init; }

    /// <summary>
    /// Maximum days allowed for account tier
    /// </summary>
    [JsonPropertyName("max_days")]
    public required int MaxDays { get; init; }

    /// <summary>
    /// User's account type (free, hobby, professional, premium)
    /// </summary>
    [JsonPropertyName("account_type")]
    public required string AccountType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
