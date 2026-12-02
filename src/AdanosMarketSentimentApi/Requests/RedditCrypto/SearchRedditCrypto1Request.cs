using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the SearchRedditCrypto1 operation.
/// </summary>
public sealed record SearchRedditCrypto1Request
{
    /// <summary>
    /// Search query (minimum 2 non-$ characters after trimming)
    /// </summary>
    [MinLength(2)]
    public required string Q { get; init; }

    /// <summary>
    /// Maximum number of results to return
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;
}
