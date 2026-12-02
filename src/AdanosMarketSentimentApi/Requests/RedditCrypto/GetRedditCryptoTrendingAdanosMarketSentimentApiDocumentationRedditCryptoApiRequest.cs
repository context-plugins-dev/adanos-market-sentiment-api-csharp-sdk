using System;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi operation.
/// </summary>
public sealed record GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
{
    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// Deprecated v1 compatibility shorthand. Prefer <c>from</c> and <c>to</c> for reproducible UTC date windows.
    /// </summary>
    [Minimum(1)]
    [Maximum(365)]
    public int? Days { get; init; }

    /// <summary>
    /// Maximum tokens to return
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Pagination offset
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;
}
