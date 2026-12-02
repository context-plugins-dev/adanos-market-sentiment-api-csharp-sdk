using System;
using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.NewsStocks;

/// <summary>
/// The inputs of the CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi operation.
/// </summary>
public sealed record CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest
{
    /// <summary>
    /// Comma-separated list of ticker symbols (e.g., TSLA,NVDA,AMD)
    /// </summary>
    [MaxLength(200)]
    public required string Tickers { get; init; }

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
