using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.XTwitterStocks;

/// <summary>
/// The inputs of the CompareXStocks operation.
/// </summary>
public sealed record CompareXStocksRequest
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
