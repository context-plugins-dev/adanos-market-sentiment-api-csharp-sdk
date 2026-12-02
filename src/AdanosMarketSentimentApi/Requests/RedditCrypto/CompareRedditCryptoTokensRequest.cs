using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the CompareRedditCryptoTokens operation.
/// </summary>
public sealed record CompareRedditCryptoTokensRequest
{
    /// <summary>
    /// Comma-separated symbols (e.g., BTC,ETH,SOL)
    /// </summary>
    public required string Symbols { get; init; }

    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }
}
