using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Service-level News market sentiment across all tracked stocks.
/// </summary>
public record NewsMarketSentimentResponse
{
    /// <summary>
    /// Service-wide News heat score relative to the service's trailing 90-day baseline. Around 50 = normal coverage heat, higher values = hotter-than-usual coverage.
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScoreNewsMarketSentimentResponse BuzzScore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendNewsSearchSummary? Trend { get; init; }

    /// <summary>
    /// News mentions across the selected period
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Exact distinct article count across the selected UTC period
    /// </summary>
    [JsonPropertyName("unique_articles")]
    [Minimum(0)]
    public required int UniqueArticles { get; init; }

    /// <summary>
    /// Exact distinct news-source breadth across the selected UTC period
    /// </summary>
    [JsonPropertyName("source_count")]
    [Minimum(0)]
    public required int SourceCount { get; init; }

    /// <summary>
    /// Number of tickers with news activity in the selected period
    /// </summary>
    [JsonPropertyName("active_tickers")]
    [Minimum(0)]
    public required int ActiveTickers { get; init; }

    /// <summary>
    /// Service-wide average news sentiment score
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreNewsMarketSentimentResponse? SentimentScore { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("positive_count")]
    [Minimum(0)]
    public required int PositiveCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bearish_pct with mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("negative_count")]
    [Minimum(0)]
    public required int NegativeCount { get; init; }

    /// <summary>
    /// Deprecated. Prefer bullish_pct, bearish_pct and mentions for public analysis; retained for v1 compatibility.
    /// </summary>
    [JsonPropertyName("neutral_count")]
    [Minimum(0)]
    public required int NeutralCount { get; init; }

    /// <summary>
    /// Bullish news mention percentage
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Bearish news mention percentage
    /// </summary>
    [JsonPropertyName("bearish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BearishPct { get; init; }

    /// <summary>
    /// Daily service-wide buzz scores (oldest→newest) using the same relative baseline calibration. Length = max(requested_days, 7) for successful requests; windows before platform availability return HTTP 422.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    /// <summary>
    /// Top 5 stocks of the selected period by buzz_score. mentions and sentiment_score cover every day of the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drivers")]
    public IReadOnlyList<NewsMarketSentimentDriver>? Drivers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NewsMarketSentimentResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BuzzScore.ValueEquals(other.BuzzScore)
            && Trend.ValueEquals(other.Trend)
            && Mentions.ValueEquals(other.Mentions)
            && UniqueArticles.ValueEquals(other.UniqueArticles)
            && SourceCount.ValueEquals(other.SourceCount)
            && ActiveTickers.ValueEquals(other.ActiveTickers)
            && SentimentScore.ValueEquals(other.SentimentScore)
            && PositiveCount.ValueEquals(other.PositiveCount)
            && NegativeCount.ValueEquals(other.NegativeCount)
            && NeutralCount.ValueEquals(other.NeutralCount)
            && BullishPct.ValueEquals(other.BullishPct)
            && BearishPct.ValueEquals(other.BearishPct)
            && TrendHistory.ValueEquals(other.TrendHistory)
            && Drivers.ValueEquals(other.Drivers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BuzzScore);
        hash.AddValue(Trend);
        hash.AddValue(Mentions);
        hash.AddValue(UniqueArticles);
        hash.AddValue(SourceCount);
        hash.AddValue(ActiveTickers);
        hash.AddValue(SentimentScore);
        hash.AddValue(PositiveCount);
        hash.AddValue(NegativeCount);
        hash.AddValue(NeutralCount);
        hash.AddValue(BullishPct);
        hash.AddValue(BearishPct);
        hash.AddValue(TrendHistory);
        hash.AddValue(Drivers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
