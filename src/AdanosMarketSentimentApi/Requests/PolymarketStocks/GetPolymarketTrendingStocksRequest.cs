using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.PolymarketStocks;

/// <summary>
/// The inputs of the GetPolymarketTrendingStocks operation.
/// </summary>
public sealed record GetPolymarketTrendingStocksRequest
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
    /// Maximum stocks to return
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Number of items to skip
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter by asset type. Omit or use 'all' for all assets.
    /// </summary>
    public TypeGetPolymarketTrendingStocks? Type { get; init; }
}
