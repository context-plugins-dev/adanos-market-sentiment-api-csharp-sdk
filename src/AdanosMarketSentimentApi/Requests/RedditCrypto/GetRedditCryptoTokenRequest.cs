using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the GetRedditCryptoToken operation.
/// </summary>
public sealed record GetRedditCryptoTokenRequest
{
    /// <summary>
    /// Crypto symbol (e.g., BTC, $ETH, SOL)
    /// </summary>
    [RegularExpression("^\\$?[A-Za-z0-9]{1,20}$")]
    public required string Symbol { get; init; }

    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }
}
