using AdanosMarketSentimentApi.Models;

namespace AdanosMarketSentimentApi.Requests.FinanceSentiment;

/// <summary>
/// The inputs of the AnalyzeSentimentText operation.
/// </summary>
public sealed record AnalyzeSentimentTextRequest
{
    public required SentimentAnalyzeRequest Body { get; init; }
}
