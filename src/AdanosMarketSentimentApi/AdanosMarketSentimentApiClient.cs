using System.Net.Http;
using AdanosMarketSentimentApi.Api;
using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Configuration;
using AdanosMarketSentimentApi.Core.Logging;
using AdanosMarketSentimentApi.Core.Models;

namespace AdanosMarketSentimentApi;

/// <summary>
/// Scores the sentiment of financial text you send, such as a headline or a sentence about a company. Uses Adanos News Sentiment 5.5. Professional plan.
/// </summary>
public sealed class AdanosMarketSentimentApiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AdanosMarketSentimentApiClient(HttpClient httpClient, AdanosMarketSentimentApiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AdanosMarketSentimentApiClient/1.50.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.50.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ADANOS_MARKET_SENTIMENT_API_LOG"),
            "AdanosMarketSentimentApiClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    /// <summary>
    /// Scores the sentiment of financial text you send, such as a headline or a sentence about a company. Uses Adanos News Sentiment 5.5. Professional plan.
    /// </summary>
    public FinanceSentiment FinanceSentiment => field ??= new FinanceSentiment(_rawClient, _server, _auth);

    /// <summary>
    /// Public status endpoints. No API key needed. Each one reports whether its platform is collecting data and when it last did.
    /// </summary>
    public HealthCheck HealthCheck => field ??= new HealthCheck(_rawClient, _server);

    /// <summary>
    /// Editorial/news sentiment with source breadth. Use <c>source</c> on supported endpoints to isolate a publisher or canonical source id.
    /// </summary>
    public NewsStocks NewsStocks => field ??= new NewsStocks(_rawClient, _server, _auth);

    /// <summary>
    /// Stock-related prediction markets on Polymarket. Signals come from trades, prices, liquidity and order books. Activity is counted in trades and markets (<c>trade_count</c>, <c>market_count</c>).
    /// </summary>
    public PolymarketStocks PolymarketStocks => field ??= new PolymarketStocks(_rawClient, _server, _auth);

    /// <summary>
    /// Token discussion from posts and comments in crypto subreddits. It mirrors Reddit Stocks, with <c>/token/{symbol}</c> in place of <c>/stock/{ticker}</c> and without the sector, country and AI explanation endpoints.
    /// </summary>
    public RedditCrypto RedditCrypto => field ??= new RedditCrypto(_rawClient, _server, _auth);

    /// <summary>
    /// Stock discussion from posts and comments in investing subreddits. A reply without a ticker inherits the ticker of its thread. Start with <c>/trending</c>, then open <c>/stock/{ticker}</c> or track a watchlist with <c>/compare</c>.
    /// </summary>
    public RedditStocks RedditStocks => field ??= new RedditStocks(_rawClient, _server, _auth);

    /// <summary>
    /// Stock discussion on X/Twitter, collected from cashtag tweets and their replies. Likes are reported as <c>total_upvotes</c>.
    /// </summary>
    public XTwitterStocks XTwitterStocks => field ??= new XTwitterStocks(_rawClient, _server, _auth);
}
