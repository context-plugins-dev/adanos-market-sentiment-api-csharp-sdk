using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.PolymarketStocks;

/// <summary>
/// The inputs of the GetPolymarketStockRawMentions operation.
/// </summary>
public sealed record GetPolymarketStockRawMentionsRequest
{
    /// <summary>
    /// Instrument Graph key, case-insensitive: the company key for a stock (AAPL, BNY, BRK, SKHY), the product key for an ETF (SPY, EWG). 1-32 ASCII letters/digits with an optional documented venue suffix (SAP.DE). Share classes (BRK.A, BRK-B), cashtags and unknown suffixes return 422; other keys that are not Graph keys return 404. Listing aliases and keys used before the Graph switch are not accepted; use <c>/search</c> to find a company's key.
    /// </summary>
    [RegularExpression("^(?=[A-Za-z0-9.]{1,32}$)[A-Za-z0-9]+(?:\\.(?:[Aa][Ee]|[Aa][Ss]|[Aa][Tt]|[Aa][Xx]|[Bb][Aa]|[Bb][Dd]|[Bb][Kk]|[Bb][Oo]|[Bb][Rr]|[Cc][Aa]|[Cc][Ll]|[Cc][Nn]|[Cc][Oo]|[Dd][Ee]|[Dd][Uu]|[Ff]|[Hh][Aa]|[Hh][Ee]|[Hh][Kk]|[Hh][Mm]|[Ii][Cc]|[Ii][Rr]|[Ii][Ss]|[Jj][Kk]|[Jj][Oo]|[Kk][Ll]|[Kk][Qq]|[Kk][Ss]|[Kk][Ww]|[Ll]|[Ll][Ss]|[Mm][Cc]|[Mm][Ii]|[Mm][Uu]|[Mm][Xx]|[Nn][Ee]|[Nn][Ss]|[Nn][Zz]|[Oo][Ll]|[Pp][Aa]|[Pp][Rr]|[Pp][Ss]|[Qq][Aa]|[Rr][Oo]|[Ss][Aa]|[Ss][Aa][Uu]|[Ss][Gg]|[Ss][Ii]|[Ss][Nn]|[Ss][Ss]|[Ss][Tt]|[Ss][Ww]|[Ss][Zz]|[Tt]|[Tt][Aa]|[Tt][Oo]|[Tt][Ww]|[Tt][Ww][Oo]|[Vv]|[Vv][Ii]|[Vv][Nn]|[Ww][Aa]))?$(?![\\s\\S])")]
    public required string Ticker { get; init; }

    /// <summary>
    /// Start date in YYYY-MM-DD. Inclusive UTC date.
    /// </summary>
    public From? From { get; init; }

    /// <summary>
    /// End date in YYYY-MM-DD. Inclusive UTC date. Omit to use the current UTC date.
    /// </summary>
    public To? To { get; init; }

    /// <summary>
    /// Maximum number of raw Polymarket snapshot rows to return
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Number of raw mention rows to skip for offset-based pagination.
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;
}
