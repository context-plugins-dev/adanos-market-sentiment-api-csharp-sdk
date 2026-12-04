using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Servers;

public class DefaultAdanosMarketSentimentApiDocumentationHealthCheckApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://api.adanos.com";
    }
}
