using System.Net.Http;

namespace AdanosMarketSentimentApi.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
