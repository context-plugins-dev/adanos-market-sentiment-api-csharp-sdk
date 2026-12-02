using AdanosMarketSentimentApi.Models;

namespace AdanosMarketSentimentApi.Requests.FinanceSentiment;

/// <summary>
/// The inputs of the AnalyzeSentimentText1 operation.
/// </summary>
public sealed record AnalyzeSentimentText1Request
{
    public required SentimentAnalyzeRequest Body { get; init; }
}
