using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Validation.Attributes;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Models;

/// <summary>
/// Whitelisted finance sentiment engine components
/// </summary>
public record SentimentComponentsSentimentAnalyzeResponse
{
    /// <summary>
    /// Sentiment engine version
    /// </summary>
    [JsonPropertyName("engine_version")]
    public required string EngineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// VADER compound score after finance lexicon tuning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vader_compound")]
    public VaderCompound? VaderCompound { get; init; }

    /// <summary>
    /// RoBERTa ONNX sentiment score when ensemble inference runs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roberta_score")]
    public RobertaScore? RobertaScore { get; init; }

    /// <summary>
    /// Emoji-derived sentiment score
    /// </summary>
    [JsonPropertyName("emoji_score")]
    [Minimum(-1.0)]
    [Maximum(1.0)]
    public required double EmojiScore { get; init; }

    /// <summary>
    /// Directional finance phrase adjustment
    /// </summary>
    [JsonPropertyName("phrase_adjustment")]
    public required double PhraseAdjustment { get; init; }

    /// <summary>
    /// Directional finance phrases matched by the engine
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phrase_matches")]
    public IReadOnlyList<SentimentPhraseMatch>? PhraseMatches { get; init; }

    /// <summary>
    /// Contextual finance phrases that dampened or informed scoring
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contextual_finance_matches")]
    public IReadOnlyList<string>? ContextualFinanceMatches { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SentimentComponentsSentimentAnalyzeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EngineVersion.ValueEquals(other.EngineVersion)
            && VaderCompound.ValueEquals(other.VaderCompound)
            && RobertaScore.ValueEquals(other.RobertaScore)
            && EmojiScore.ValueEquals(other.EmojiScore)
            && PhraseAdjustment.ValueEquals(other.PhraseAdjustment)
            && PhraseMatches.ValueEquals(other.PhraseMatches)
            && ContextualFinanceMatches.ValueEquals(other.ContextualFinanceMatches)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EngineVersion);
        hash.AddValue(VaderCompound);
        hash.AddValue(RobertaScore);
        hash.AddValue(EmojiScore);
        hash.AddValue(PhraseAdjustment);
        hash.AddValue(PhraseMatches);
        hash.AddValue(ContextualFinanceMatches);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
