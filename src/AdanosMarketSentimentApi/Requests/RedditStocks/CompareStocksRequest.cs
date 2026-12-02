using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.RedditStocks;

/// <summary>
/// The inputs of the CompareStocks operation.
/// </summary>
public sealed record CompareStocksRequest
{
    /// <summary>
    /// Comma-separated list of ticker symbols (e.g., TSLA,NVDA,AMD)
    /// </summary>
    public required string Tickers { get; init; }

    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }
}
