using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Exceptions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Request;
using AdanosMarketSentimentApi.Core.Response;
using AdanosMarketSentimentApi.Errors;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Requests.XTwitterStocks;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Stock discussion on X/Twitter, collected from cashtag tweets and their replies. Likes are reported as <c>total_upvotes</c>.
/// </summary>
public sealed class XTwitterStocks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal XTwitterStocks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Compare stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareXStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 stocks side by side using X/Twitter metrics over the same UTC calendar-day period.
    /// <para>
    /// Use it for watchlists: one compact row per ticker.
    /// Results are sorted by <c>buzz_score</c> descending and include <c>trend</c>, <c>trend_history</c>, <c>mentions</c>, <c>unique_tweets</c>, <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c> and <c>total_upvotes</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use <c>/search</c> to check support.
    /// </para>
    /// </remarks>
    public Task<XCompareResponse> CompareXStocks(CompareXStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/compare"),
            [],
            [new Param("tickers", request.Tickers), new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XCompareResponse>(),
            CompareXStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXMarketSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one reading for all X/Twitter stock discussion: overall buzz, sentiment split, activity trend, breadth and the <c>drivers</c> behind it, ranked by <c>buzz_score</c>.
    /// <para>
    /// Here <c>buzz_score</c> compares overall X stock discussion with its own trailing 90-day baseline:
    /// - around <c>50</c> = normal X market activity
    /// - higher = more active than usual
    /// - lower = quieter than usual
    /// </para>
    /// <para>
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Use <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c> for direction.
    /// </para>
    /// </remarks>
    public Task<XMarketSentimentResponse> GetXMarketSentiment(GetXMarketSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/market-sentiment"),
            [],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XMarketSentimentResponse>(),
            GetXMarketSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dataset statistics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns high-level coverage and freshness metrics for the X/Twitter dataset.
    /// <para>
    /// Includes:
    /// - total X mentions in the database
    /// - number of unique tickers with X mentions
    /// - today's UTC X mention and distinct ticker counts
    /// - supported ticker count from the reference universe
    /// </para>
    /// </remarks>
    public Task<XStatsResponse> GetXStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XStatsResponse>(),
            GetXStatsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// AI explanation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StockExplanationResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXStockExplanationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an AI-generated explanation for why a stock is trending on X/Twitter, anchored to tweet evidence with other platforms used only as cross-check context.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>explanation</c>: 1-2 sentence summary of why the stock is trending
    /// - <c>cached</c>: whether this was served from cache
    /// - <c>generated_at</c>: when the explanation was generated
    /// - <c>model</c>: the language model that wrote the explanation
    /// </para>
    /// </remarks>
    public Task<StockExplanationResponse> GetXStockExplanation(GetXStockExplanationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/stock/{ticker}/explain"),
            [new TemplateParam("ticker", request.Ticker)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StockExplanationResponse>(),
            GetXStockExplanationError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXStockRawMentionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw tweet rows for a specific ticker within the live raw-data retention window.
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// <b>Use this endpoint when you need:</b>
    /// - tweet-level snippets
    /// - original timestamps
    /// - engagement counters on the raw rows
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - Use <c>from</c> and <c>to</c> for explicit UTC date windows
    /// - Results are ordered newest first and support deterministic <c>offset</c> + <c>limit</c> pagination
    /// - empty result sets return <c>200</c> with <c>results=[]</c>
    /// </para>
    /// </remarks>
    public Task<XRawMentionsResponse> GetXStockRawMentions(GetXStockRawMentionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/stock/{ticker}/mentions"),
            [new TemplateParam("ticker", request.Ticker)],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XRawMentionsResponse>(),
            GetXStockRawMentionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stock sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XStockDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXStockSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the X/Twitter report for one stock ticker.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized X/Twitter activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_tweets</c>, <c>total_upvotes</c>: volume and engagement signals
    /// - <c>daily_trend</c>: daily X/Twitter activity and sentiment values
    /// - <c>top_tweets</c>: representative high-engagement tweets from the selected period
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the ticker is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// ticker is unsupported.
    /// </para>
    /// </remarks>
    public Task<XStockDetailResponse> GetXStockSentiment(GetXStockSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/stock/{ticker}"),
            [new TemplateParam("ticker", request.Ticker)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XStockDetailResponse>(),
            GetXStockSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="XTrendingCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXTrendingCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the countries with the strongest aggregated X/Twitter stock discussion in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>total_upvotes</c>: volume and engagement signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the country result
    /// - <c>trend_history</c>: independent daily country buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period <c>buzz_score</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<XTrendingCountry>> GetXTrendingCountries(GetXTrendingCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/trending/countries"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<XTrendingCountry>>(),
            GetXTrendingCountriesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending sectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="XTrendingSector"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXTrendingSectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the sectors with the strongest aggregated X/Twitter stock discussion in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>total_upvotes</c>: volume and engagement signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the sector result
    /// - <c>trend_history</c>: independent daily sector buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period <c>buzz_score</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<XTrendingSector>> GetXTrendingSectors(GetXTrendingSectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/trending/sectors"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<XTrendingSector>>(),
            GetXTrendingSectorsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="XTrendingStock"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetXTrendingStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the stocks with the strongest X/Twitter discussion activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_tweets</c>, <c>total_upvotes</c>: volume and engagement signals
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<XTrendingStock>> GetXTrendingStocks(GetXTrendingStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/trending"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("type", request.Type),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<XTrendingStock>>(),
            GetXTrendingStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchXStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search stocks by ticker, company name or alias in the X/Twitter universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// </remarks>
    public Task<XSearchResponse> SearchXStocks(SearchXStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XSearchResponse>(),
            SearchXStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
