using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.Enums;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Trending country with aggregated buzz metrics from Reddit.
/// </summary>
public record TrendingCountry
{
    /// <summary>
    /// Aggregated Buzz Score (0-100)
    /// </summary>
    [JsonPropertyName("buzz_score")]
    [Minimum(0.0)]
    [Maximum(100.0)]
    public required double BuzzScore { get; init; }

    /// <summary>
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </summary>
    [JsonPropertyName("trend")]
    public required TrendVariantHzabpc Trend
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total attributed mentions, including inherited thread-context mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    public required int Mentions { get; init; }

    /// <summary>
    /// Number of unique tickers mentioned
    /// </summary>
    [JsonPropertyName("unique_tickers")]
    public required int UniqueTickers { get; init; }

    /// <summary>
    /// Number of subreddits with mentions
    /// </summary>
    [JsonPropertyName("subreddit_count")]
    public required int SubredditCount { get; init; }

    /// <summary>
    /// Weighted average sentiment (-1 bearish to +1 bullish)
    /// </summary>
    [JsonPropertyName("sentiment_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double SentimentScore { get; init; }

    /// <summary>
    /// Percentage of sentiment-labeled mentions that are bullish
    /// </summary>
    [JsonPropertyName("bullish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BullishPct { get; init; }

    /// <summary>
    /// Percentage of sentiment-labeled mentions that are bearish
    /// </summary>
    [JsonPropertyName("bearish_pct")]
    [Minimum(0)]
    [Maximum(100)]
    public required int BearishPct { get; init; }

    /// <summary>
    /// Total upvotes across attributed mentions
    /// </summary>
    [JsonPropertyName("total_upvotes")]
    public required int TotalUpvotes { get; init; }

    /// <summary>
    /// Daily dimension buzz scores (oldest to newest). Length follows the resolved period, with a minimum of 7 values. Every slot describes only its UTC calendar day. The live final value describes today so far and can differ from period buzz_score. Closed historical windows end at <c>to</c>.
    /// </summary>
    [JsonPropertyName("trend_history")]
    public required IReadOnlyList<double> TrendHistory
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Top 5 tickers by mentions
    /// </summary>
    [JsonPropertyName("top_tickers")]
    [MaxLength(5)]
    public required IReadOnlyList<string> TopTickers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Country name
    /// </summary>
    [JsonPropertyName("country")]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrendingCountry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BuzzScore.ValueEquals(other.BuzzScore)
            && Trend.ValueEquals(other.Trend)
            && Mentions.ValueEquals(other.Mentions)
            && UniqueTickers.ValueEquals(other.UniqueTickers)
            && SubredditCount.ValueEquals(other.SubredditCount)
            && SentimentScore.ValueEquals(other.SentimentScore)
            && BullishPct.ValueEquals(other.BullishPct)
            && BearishPct.ValueEquals(other.BearishPct)
            && TotalUpvotes.ValueEquals(other.TotalUpvotes)
            && TrendHistory.ValueEquals(other.TrendHistory)
            && TopTickers.ValueEquals(other.TopTickers)
            && Country.ValueEquals(other.Country)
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
        hash.AddValue(SubredditCount);
        hash.AddValue(SentimentScore);
        hash.AddValue(BullishPct);
        hash.AddValue(BearishPct);
        hash.AddValue(TotalUpvotes);
        hash.AddValue(TrendHistory);
        hash.AddValue(TopTickers);
        hash.AddValue(Country);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
