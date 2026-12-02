using System;
using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi operation.
/// </summary>
public sealed record GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
{
    /// <summary>
    /// Crypto symbol (e.g., BTC, $ETH, SOL)
    /// </summary>
    [RegularExpression("^\\$?[A-Za-z0-9]{1,20}$")]
    public required string Symbol { get; init; }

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
}
