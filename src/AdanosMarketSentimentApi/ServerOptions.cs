using AdanosMarketSentimentApi.Servers;

namespace AdanosMarketSentimentApi;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultAdanosMarketSentimentApiDocumentationHealthCheckApiOptions DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
