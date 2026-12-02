using System;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi operation.
/// </summary>
public sealed record CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
{
    /// <summary>
    /// Comma-separated symbols (e.g., BTC,ETH,SOL)
    /// </summary>
    public required string Symbols { get; init; }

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
