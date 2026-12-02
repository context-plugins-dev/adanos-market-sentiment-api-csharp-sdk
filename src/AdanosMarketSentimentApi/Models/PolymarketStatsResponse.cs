using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Polymarket service statistics.
/// </summary>
public record PolymarketStatsResponse
{
    /// <summary>
    /// Total Polymarket trade activity from daily aggregates
    /// </summary>
    [JsonPropertyName("total_trades")]
    [Minimum(0)]
    public required int TotalTrades { get; init; }

    /// <summary>
    /// Distinct Polymarket condition_id count
    /// </summary>
    [JsonPropertyName("total_markets")]
    [Minimum(0)]
    public required int TotalMarkets { get; init; }

    /// <summary>
    /// Distinct tickers with Polymarket market rows in the database
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    [Minimum(0)]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Currently open Polymarket markets where active=true, closed=false and end_date has not passed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_markets_current")]
    [Minimum(0)]
    public int? OpenMarketsCurrent { get; init; } = 0;

    /// <summary>
    /// Distinct tickers with at least one currently open Polymarket market
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("open_tickers_current")]
    [Minimum(0)]
    public int? OpenTickersCurrent { get; init; } = 0;

    /// <summary>
    /// Distinct Polymarket condition_id values with UTC-day trade activity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traded_markets_today")]
    [Minimum(0)]
    public int? TradedMarketsToday { get; init; } = 0;

    /// <summary>
    /// Distinct tickers with UTC-day Polymarket trade activity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("traded_tickers_today")]
    [Minimum(0)]
    public int? TradedTickersToday { get; init; } = 0;

    /// <summary>
    /// Polymarket trade activity during today's UTC date
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trades_today")]
    [Minimum(0)]
    public int? TradesToday { get; init; } = 0;

    /// <summary>
    /// Number of Instrument Graph keys Polymarket accepts (company keys and ETF product keys), as on News
    /// </summary>
    [JsonPropertyName("supported_tickers")]
    [Minimum(0)]
    public required int SupportedTickers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
