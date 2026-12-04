using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models.AnyOf;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending sector with aggregated buzz metrics from X/Twitter.
/// </summary>
public record XTrendingSector
{
    /// <summary>
    /// Aggregated Buzz Score (0-100) from X mentions
    /// </summary>
    [JsonPropertyName("buzz_score")]
    public required BuzzScore BuzzScore
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required TrendVariantOqwhuq Trend
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total tweet mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Number of unique tickers mentioned
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Exact distinct author breadth across the selected UTC period
    /// </summary>
    [JsonPropertyName("unique_authors")]
    public required int UniqueAuthors { get; init; }

    /// <summary>
    /// Weighted average sentiment (-1 bearish to +1 bullish)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScoreXTrendingSector? SentimentScore { get; init; }

    /// <summary>
    /// Percentage of bullish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPctXTrendingSector? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPctXTrendingSector? BearishPct { get; init; }

    /// <summary>
    /// Total likes across all mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_upvotes")]
    public TotalUpvotes? TotalUpvotes { get; init; }

    /// <summary>
    /// Daily dimension buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values. Every slot describes only its UTC calendar day. The live final value describes today so far and can differ from period buzz_score. Closed historical windows end at <c>to</c>. Historical author breadth is rebuilt from daily author_distribution where available and may conservatively approximate exact cross-ticker author de-duplication.
    /// </summary>
    [JsonPropertyName("trend_history")]
    public required IReadOnlyList<double> TrendHistory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Top 5 tickers by mention count in this dimension
    /// </summary>
    [JsonPropertyName("top_tickers")]
    [MaxLength(5)]
    public required IReadOnlyList<string> TopTickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Industry sector name
    /// </summary>
    [JsonPropertyName("sector")]
    public required string Sector
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(XTrendingSector? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BuzzScore.ValueEquals(other.BuzzScore)
            && Trend.ValueEquals(other.Trend)
            && Mentions.ValueEquals(other.Mentions)
            && UniqueTickers.ValueEquals(other.UniqueTickers)
            && UniqueAuthors.ValueEquals(other.UniqueAuthors)
            && SentimentScore.ValueEquals(other.SentimentScore)
            && BullishPct.ValueEquals(other.BullishPct)
            && BearishPct.ValueEquals(other.BearishPct)
            && TotalUpvotes.ValueEquals(other.TotalUpvotes)
            && TrendHistory.ValueEquals(other.TrendHistory)
            && TopTickers.ValueEquals(other.TopTickers)
            && Sector.ValueEquals(other.Sector)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BuzzScore);
        hash.AddValue(Trend);
        hash.AddValue(Mentions);
        hash.AddValue(UniqueTickers);
        hash.AddValue(UniqueAuthors);
        hash.AddValue(SentimentScore);
        hash.AddValue(BullishPct);
        hash.AddValue(BearishPct);
        hash.AddValue(TotalUpvotes);
        hash.AddValue(TrendHistory);
        hash.AddValue(TopTickers);
        hash.AddValue(Sector);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
