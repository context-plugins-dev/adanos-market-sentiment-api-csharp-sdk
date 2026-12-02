using System.ComponentModel.DataAnnotations;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Requests.NewsStocks;

/// <summary>
/// The inputs of the CompareNewsStocks operation.
/// </summary>
public sealed record CompareNewsStocksRequest
{
    /// <summary>
    /// Comma-separated News tickers. News company key: 1-32 ASCII letters/digits with an optional documented venue suffix, case-insensitive. Examples: BRK, EADSY, ABX.DE. Share classes (BRK.A, BRK.B, BRK-B), hyphens, ampersands, cashtags and unknown suffixes return 422. A documented suffix resolves only if assigned to that issuer; other well-formed keys return 404 on individual endpoints. One issuer is one time series; ETFs stay separate issuers. Venue suffixes: .AE, .AS, .AT, .AX, .BA, .BD, .BK, .BO, .BR, .CA, .CL, .CN, .CO, .DE, .DU, .F, .HA, .HE, .HK, .HM, .IC, .IR, .IS, .JK, .JO, .KL, .KQ, .KS, .KW, .L, .LS, .MC, .MI, .MU, .MX, .NE, .NS, .NZ, .OL, .PA, .PR, .PS, .QA, .RO, .SA, .SAU, .SG, .SI, .SN, .SS, .ST, .SW, .SZ, .T, .TA, .TO, .TW, .TWO, .V, .VI, .VN, .WA. Unknown keys, ambiguous keys and known companies without activity return zero-activity entries; Compare does not distinguish these states.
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
