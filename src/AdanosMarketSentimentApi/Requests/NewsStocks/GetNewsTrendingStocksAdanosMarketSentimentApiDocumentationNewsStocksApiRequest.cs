using System;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Requests.NewsStocks;

/// <summary>
/// The inputs of the GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi operation.
/// </summary>
public sealed record GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest
{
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

    /// <summary>
    /// Maximum number of results
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Number of items to skip for pagination
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter by asset type. Omit or use 'all' for all assets.
    /// </summary>
    public TypeGetNewsTrendingStocks? Type { get; init; }

    /// <summary>
    /// Optional source filter (strict canonical source id or known alias)
    /// </summary>
    public string? Source { get; init; }
}
