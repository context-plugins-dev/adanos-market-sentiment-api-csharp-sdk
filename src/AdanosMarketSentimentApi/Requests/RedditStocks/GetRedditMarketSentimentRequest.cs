using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditStocks;

/// <summary>
/// The inputs of the GetRedditMarketSentiment operation.
/// </summary>
public sealed record GetRedditMarketSentimentRequest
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
