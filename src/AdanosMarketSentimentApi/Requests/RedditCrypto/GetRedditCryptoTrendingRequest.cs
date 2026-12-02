using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the GetRedditCryptoTrending operation.
/// </summary>
public sealed record GetRedditCryptoTrendingRequest
{
    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }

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
