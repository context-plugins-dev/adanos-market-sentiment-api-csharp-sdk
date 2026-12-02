using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Requests.PolymarketStocks;

/// <summary>
/// The inputs of the SearchPolymarketStocks operation.
/// </summary>
public sealed record SearchPolymarketStocksRequest
{
    /// <summary>
    /// Search query (minimum 2 non-$ characters after trimming)
    /// </summary>
    [StringLength(50, MinimumLength = 2)]
    public required string Q { get; init; }

    /// <summary>
    /// Maximum number of results to return
    /// </summary>
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;
}
