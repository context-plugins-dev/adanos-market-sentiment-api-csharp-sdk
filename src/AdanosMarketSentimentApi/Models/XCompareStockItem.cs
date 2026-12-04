using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Individual stock in X/Twitter comparison.
/// </summary>
public record XCompareStockItem
{
    /// <summary>
    /// Stock ticker symbol
    /// </summary>
    [JsonPropertyName("ticker")]
    public required string Ticker
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Company name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_name")]
    public CompanyName? CompanyName { get; init; }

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
    /// Activity momentum over the current 3 UTC days vs previous 3 UTC days, not price movement. Null when no qualifying X data exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend")]
    public TrendNewsSearchSummary? Trend { get; init; }

    /// <summary>
    /// Total tweet mentions
    /// </summary>
    [JsonPropertyName("mentions")]
    [Minimum(0)]
    public required int Mentions { get; init; }

    /// <summary>
    /// Number of unique tweets mentioning this ticker (distinct tweet_id)
    /// </summary>
    [JsonPropertyName("unique_tweets")]
    [Minimum(0)]
    public required int UniqueTweets { get; init; }

    /// <summary>
    /// Average sentiment score from tweet analysis (-1 to +1)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sentiment_score")]
    public SentimentScore? SentimentScore { get; init; }

    /// <summary>
    /// Percentage of bullish tweet mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bullish_pct")]
    public BullishPct? BullishPct { get; init; }

    /// <summary>
    /// Percentage of bearish tweet mentions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bearish_pct")]
    public BearishPct? BearishPct { get; init; }

    /// <summary>
    /// Total likes across all tweet mentions
    /// </summary>
    [JsonPropertyName("total_upvotes")]
    [Minimum(0)]
    public required int TotalUpvotes { get; init; }

    /// <summary>
    /// Daily buzz history (oldest to newest). Length follows the resolved period, with a minimum of 7 values when data exists. Closed historical windows end at <c>to</c>. Empty when no qualifying data exists.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trend_history")]
    public IReadOnlyList<double>? TrendHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(XCompareStockItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Ticker.ValueEquals(other.Ticker)
            && CompanyName.ValueEquals(other.CompanyName)
            && BuzzScore.ValueEquals(other.BuzzScore)
            && Trend.ValueEquals(other.Trend)
            && Mentions.ValueEquals(other.Mentions)
            && UniqueTweets.ValueEquals(other.UniqueTweets)
            && SentimentScore.ValueEquals(other.SentimentScore)
            && BullishPct.ValueEquals(other.BullishPct)
            && BearishPct.ValueEquals(other.BearishPct)
            && TotalUpvotes.ValueEquals(other.TotalUpvotes)
            && TrendHistory.ValueEquals(other.TrendHistory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Ticker);
        hash.AddValue(CompanyName);
        hash.AddValue(BuzzScore);
        hash.AddValue(Trend);
        hash.AddValue(Mentions);
        hash.AddValue(UniqueTweets);
        hash.AddValue(SentimentScore);
        hash.AddValue(BullishPct);
        hash.AddValue(BearishPct);
        hash.AddValue(TotalUpvotes);
        hash.AddValue(TrendHistory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
