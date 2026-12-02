using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditCrypto;

/// <summary>
/// The inputs of the GetRedditCryptoMarketSentiment operation.
/// </summary>
public sealed record GetRedditCryptoMarketSentimentRequest
{
    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }
}
