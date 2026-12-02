using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Authentication;
using AdanosMarketSentimentApi.Core.Authentication.ApiKey;

namespace AdanosMarketSentimentApi;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyAuth { get; }

    public AuthSchemes(AdanosMarketSentimentApiClientOptions options)
    {
        ApiKeyAuth =
            ApiKeyHeaderScheme.Create(
                "ApiKeyAuth",
                "X-API-Key",
                options.ApiKeyAuthProvider,
                options.ApiKeyAuth ?? EnvironmentVariables.Get("ADANOS_MARKET_SENTIMENT_API_API_KEY_AUTH"));
    }
}
