using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Exceptions;
using AdanosMarketSentimentApi.Core.Extensions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Request;
using AdanosMarketSentimentApi.Core.Response;
using AdanosMarketSentimentApi.Errors;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Requests.NewsStocks;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Editorial/news sentiment with source breadth. Use <c>source</c> on supported endpoints to isolate a publisher or canonical source id.
/// </summary>
public sealed class NewsStocks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NewsStocks(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareNewsStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 companies side by side using news coverage.
    /// <para>
    /// Use it for watchlists: one compact row per ticker.
    /// Results are sorted by <c>buzz_score</c> descending and include <c>trend</c>, <c>trend_history</c>, <c>source_count</c>, <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use <c>/search</c> to check support.
    /// </para>
    /// </remarks>
    public Task<NewsCompareResponse> CompareNewsStocks(CompareNewsStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/compare"),
            [],
            [new Param("tickers", request.Tickers), new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsCompareResponse>(),
            CompareNewsStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Compare stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare multiple stock tickers side by side using the news sentiment dataset and buzz model.
    /// <para>
    /// Use it when you already know the tickers and want a compact ranked table instead of full detail reports.
    /// Results are sorted by <c>buzz_score</c> descending and include <c>trend</c>, <c>trend_history</c>, <c>source_count</c>, <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// </remarks>
    public Task<NewsCompareResponse> CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/compare"),
            [],
            [
                new Param("tickers", request.Tickers),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsCompareResponse>(),
            CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsMarketSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one reading for all stock news coverage: overall buzz, sentiment split, activity trend, breadth and the <c>drivers</c> behind it, ranked by <c>buzz_score</c>.
    /// <para>
    /// Here <c>buzz_score</c> compares overall stock news flow with its own trailing 90-day baseline:
    /// - around <c>50</c> = normal news activity
    /// - higher = broader coverage than usual
    /// - lower = quieter than usual
    /// </para>
    /// <para>
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Use <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c> for direction.
    /// </para>
    /// </remarks>
    public Task<NewsMarketSentimentResponse> GetNewsMarketSentiment(GetNewsMarketSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/market-sentiment"),
            [],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsMarketSentimentResponse>(),
            GetNewsMarketSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market Sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the service-level News market sentiment snapshot across all tracked stocks when you want a single News-wide market state instead of per-ticker rankings.
    /// It includes service-wide buzz, sentiment split, activity trend, breadth metrics and the top drivers by current <c>buzz_score</c>.
    /// <para>
    /// <c>buzz_score</c> here means relative News market heat, not pure bullishness.
    /// It measures how hot overall stock news flow is versus News' own trailing 90-day baseline:
    /// - around <c>50</c> = normal news activity
    /// - higher = broader coverage than usual
    /// - lower = quieter than usual
    /// </para>
    /// <para>
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Use <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c> for direction.
    /// </para>
    /// </remarks>
    public Task<NewsMarketSentimentResponse> GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/market-sentiment"),
            [],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsMarketSentimentResponse>(),
            GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dataset statistics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns high-level coverage statistics for the news stocks dataset.
    /// <para>
    /// Includes:
    /// - total mention rows stored
    /// - distinct tickers with news data
    /// - today's UTC mention and distinct ticker counts
    /// - total supported tickers in the reference universe
    /// </para>
    /// </remarks>
    public Task<NewsStatsResponse> GetNewsStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsStatsResponse>(),
            GetNewsStatsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockExplanationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an AI-generated explanation for why a stock is trending in the news dataset, anchored to article evidence.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>explanation</c>: 1-2 sentence summary of why the stock is trending
    /// - <c>cached</c>: whether this was served from cache
    /// - <c>generated_at</c>: when the explanation was generated
    /// - <c>model</c>: the language model that wrote the explanation
    /// </para>
    /// </remarks>
    public Task<StockExplanationResponse> GetNewsStockExplanation(GetNewsStockExplanationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/news/stocks/v1/stock/{ticker}/explain"),
            [new TemplateParam("ticker", request.Ticker)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StockExplanationResponse>(),
            GetNewsStockExplanationError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockExplanation1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an AI-generated explanation for why a stock is trending in the news dataset, anchored to article evidence.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>explanation</c>: 1-2 sentence summary of why the stock is trending
    /// - <c>cached</c>: whether this was served from cache
    /// - <c>generated_at</c>: when the explanation was generated
    /// - <c>model</c>: which LLM model generated the explanation
    /// </para>
    /// </remarks>
    public Task<StockExplanationResponse> GetNewsStockExplanation1(GetNewsStockExplanation1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/stock/{ticker}/explain"),
            [new TemplateParam("ticker", request.Ticker)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StockExplanationResponse>(),
            GetNewsStockExplanation1Error.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockMentionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw news mention rows for a specific stock ticker within the live raw-data retention window.
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// <b>Use this endpoint when you need:</b>
    /// - article-level snippets
    /// - original timestamps
    /// - source attribution for raw rows
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - Use <c>from</c> and <c>to</c> for explicit UTC date windows
    /// - Results are ordered newest first and support deterministic <c>offset</c> + <c>limit</c> pagination
    /// - supported tickers with no rows return <c>200</c> with <c>results=[]</c>
    /// - unsupported tickers return <c>404</c>, regardless of the requested window or offset
    /// </para>
    /// </remarks>
    public Task<NewsRawMentionsResponse> GetNewsStockMentions(GetNewsStockMentionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/news/stocks/v1/stock/{ticker}/mentions"),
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
            JsonResponse.Create<NewsRawMentionsResponse>(),
            GetNewsStockMentionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw Mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw news mention rows for a specific stock ticker within the live raw-data retention window.
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// <b>Use this endpoint when you need:</b>
    /// - article-level snippets
    /// - original timestamps
    /// - source attribution for raw rows
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - Use <c>from</c> and <c>to</c> for explicit UTC date windows
    /// - Results are ordered newest first and support deterministic <c>offset</c> + <c>limit</c> pagination
    /// - empty result sets return <c>200</c> with <c>results=[]</c>
    /// </para>
    /// </remarks>
    public Task<NewsRawMentionsResponse> GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/stock/{ticker}/mentions"),
            [new TemplateParam("ticker", request.Ticker)],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsRawMentionsResponse>(),
            GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stock sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsStockSentiment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the news report for one stock ticker.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized news activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>source_count</c>: coverage volume and source breadth signals
    /// - <c>daily_trend</c>: daily news activity and sentiment values
    /// - <c>top_mentions</c>: representative recent articles from the selected period, with source attribution
    /// - <c>top_sources</c>: top source contributors by mention count
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the ticker is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// ticker is unsupported.
    /// </para>
    /// </remarks>
    public Task<NewsStockSentiment> GetNewsStockSentiment(GetNewsStockSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/stock/{ticker}"),
            [new TemplateParam("ticker", request.Ticker)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsStockSentiment>(),
            GetNewsStockSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stock Sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsStockSentiment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Return the detailed news sentiment report for one stock ticker.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized news activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>source_count</c>: coverage volume and source breadth signals
    /// - <c>daily_trend</c>: daily news activity and sentiment values
    /// - <c>top_mentions</c>: representative recent articles from the selected period, with source attribution
    /// - <c>top_sources</c>: top source contributors by mention count
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the ticker is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// ticker is unsupported.
    /// </para>
    /// </remarks>
    public Task<NewsStockSentiment> GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/stock/{ticker}"),
            [new TemplateParam("ticker", request.Ticker)],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsStockSentiment>(),
            GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the countries with the strongest aggregated news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>source_count</c>: coverage volume and breadth signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the country result
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingCountry>> GetNewsTrendingCountries(GetNewsTrendingCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/trending/countries"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingCountry>>(),
            GetNewsTrendingCountriesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the countries with the strongest aggregated news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>source_count</c>: coverage volume and breadth signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the country result
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingCountry>> GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/trending/countries"),
            [],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingCountry>>(),
            GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending sectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingSector"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingSectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the sectors with the strongest aggregated news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>source_count</c>: coverage volume and breadth signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the sector result
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingSector>> GetNewsTrendingSectors(GetNewsTrendingSectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/trending/sectors"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingSector>>(),
            GetNewsTrendingSectorsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending sectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingSector"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the sectors with the strongest aggregated news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>source_count</c>: coverage volume and breadth signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the sector result
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingSector>> GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/trending/sectors"),
            [],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingSector>>(),
            GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingStock"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the stocks with the strongest news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>source_count</c>: coverage volume and source breadth signals
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingStock>> GetNewsTrendingStocks(GetNewsTrendingStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/trending"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("type", request.Type),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingStock>>(),
            GetNewsTrendingStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsTrendingStock"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the stocks with the strongest news coverage activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>source_count</c>: coverage volume and source breadth signals
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// <para>
    /// Use <c>source</c> only when you want the ranking filtered to one publisher or source family.
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<NewsTrendingStock>> GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/trending"),
            [],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("type", request.Type),
                new Param("source", request.Source),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsTrendingStock>>(),
            GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchNewsStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search stocks by ticker, company name or alias in the News universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// </remarks>
    public Task<NewsSearchResponse> SearchNewsStocks(SearchNewsStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsSearchResponse>(),
            SearchNewsStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="NewsSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchNewsStocks1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search stocks by ticker, company name or alias in the News universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// </remarks>
    public Task<NewsSearchResponse> SearchNewsStocks1(SearchNewsStocks1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<NewsSearchResponse>(),
            SearchNewsStocks1Error.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
