using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();
    public Environment2Options Environment2 { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(
            () => new UrlTemplate(
                Production.BaseUrl,
                path,
                [TemplateParam.ForServer("defaultHost", Production.DefaultHost)]),
            () => new UrlTemplate(
                Environment2.BaseUrl,
                path,
                [TemplateParam.ForServer("defaultHost", Environment2.DefaultHost)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{defaultHost}";
        public string DefaultHost { get; set; } = "www.example.com";
    }

    public class Environment2Options
    {
        public string BaseUrl { get; set; } = "https://{defaultHost}";
        public string DefaultHost { get; set; } = "www.example.com";
    }
}
