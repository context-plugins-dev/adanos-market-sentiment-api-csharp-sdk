using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.NewsStocks;

/// <summary>
/// The inputs of the GetNewsTrendingStocks operation.
/// </summary>
public sealed record GetNewsTrendingStocksRequest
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
    public TypeGetNewsTrendingStocksAnyOf? Type { get; init; }

    /// <summary>
    /// Optional source filter (strict canonical source id or known alias)
    /// </summary>
    public Source? Source { get; init; }
}
