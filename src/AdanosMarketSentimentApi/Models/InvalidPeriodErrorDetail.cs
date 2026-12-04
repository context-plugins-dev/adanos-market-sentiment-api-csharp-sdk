using System;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Structured error detail for invalid period windows.
/// </summary>
public record InvalidPeriodErrorDetail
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
    /// Invalid query parameter name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public Field? Field { get; init; }

    /// <summary>
    /// Invalid query parameter value
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public Value? Value { get; init; }

    /// <summary>
    /// Current UTC date used for validation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("today")]
    public Today? Today { get; init; }

    /// <summary>
    /// Resolved inclusive UTC start date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_from")]
    public PeriodFrom? PeriodFrom { get; init; }

    /// <summary>
    /// Resolved inclusive UTC end date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("period_to")]
    public PeriodTo? PeriodTo { get; init; }

    /// <summary>
    /// Earliest public data date for the platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("available_since")]
    public AvailableSince? AvailableSince { get; init; }

    /// <summary>
    /// Earliest date retained for the endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retention_from")]
    public RetentionFrom? RetentionFrom { get; init; }

    /// <summary>
    /// Number of days requested
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requested_days")]
    public RequestedDays? RequestedDays { get; init; }

    /// <summary>
    /// Maximum days accepted by the endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_days")]
    public MaxDays? MaxDays { get; init; }

    /// <summary>
    /// Platform identifier
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public Platform? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
