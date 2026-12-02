using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.PolymarketStocks;

/// <summary>
/// The inputs of the ComparePolymarketStocks operation.
/// </summary>
public sealed record ComparePolymarketStocksRequest
{
    /// <summary>
    /// Comma-separated Instrument Graph keys (max 10), same grammar as <c>/stock/{ticker}</c>. Keys that are not Graph keys return zero-activity rows without a company name.
    /// </summary>
    [MaxLength(512)]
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
