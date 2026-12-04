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
using AdanosMarketSentimentApi.Requests.RedditStocks;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Stock discussion from posts and comments in investing subreddits. A reply without a ticker inherits the ticker of its thread. Start with <c>/trending</c>, then open <c>/stock/{ticker}</c> or track a watchlist with <c>/compare</c>.
/// </summary>
public sealed class RedditStocks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RedditStocks(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 stock or ETF tickers side by side over the same UTC calendar-day period.
    /// <para>
    /// Results are sorted by <c>buzz_score</c> descending and return the same core analytics used by
    /// <c>/trending</c>: <c>buzz_score</c>, <c>trend</c>, <c>trend_history</c>, <c>mentions</c>, <c>unique_posts</c>,
    /// <c>subreddit_count</c>, <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c> and <c>total_upvotes</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use <c>/search</c> to check support.
    /// </para>
    /// <para>
    /// <c>mentions</c> includes inherited thread-context mentions. Use raw <c>/mentions</c> without
    /// <c>include_inherited</c> for explicit-only rows.
    /// </para>
    /// </remarks>
    public Task<CompareResponse> CompareStocks(CompareStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/compare"),
            [],
            [new Param("tickers", request.Tickers), new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CompareResponse>(),
            CompareStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RedditMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditMarketSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one reading for all Reddit stock discussion: overall buzz, sentiment split, activity trend, breadth and the <c>drivers</c> behind it, ranked by <c>buzz_score</c>.
    /// <para>
    /// Here <c>buzz_score</c> compares overall Reddit stock activity with its own trailing 90-day baseline:
    /// - around <c>50</c> = normal Reddit market activity
    /// - higher = more active than usual
    /// - lower = quieter than usual
    /// </para>
    /// <para>
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Use <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c> for direction.
    /// </para>
    /// <para>
    /// <c>mentions</c> includes inherited thread-context mentions. Use raw <c>/mentions</c> without
    /// <c>include_inherited</c> for explicit-only rows.
    /// </para>
    /// </remarks>
    public Task<RedditMarketSentimentResponse> GetRedditMarketSentiment(GetRedditMarketSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/market-sentiment"),
            [],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RedditMarketSentimentResponse>(),
            GetRedditMarketSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dataset statistics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RedditStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns high-level Reddit stock dataset coverage metrics for questions like:
    /// - how many stock mention rows are stored
    /// - how many distinct tickers currently have Reddit data
    /// - how many mention rows and distinct tickers are present today (UTC)
    /// - how many supported tickers exist in the reference universe
    /// <para>
    /// Today's counters start at 00:00 UTC and include post, comment and inherited
    /// thread-context mentions.
    /// </para>
    /// </remarks>
    public Task<RedditStatsResponse> GetStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RedditStatsResponse>(),
            GetStatsError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetStockExplanationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns an AI-generated explanation for why a stock is trending on Reddit, based on recent mention data and sentiment. Explanations are cached for 6 hours.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>explanation</c>: 1-2 sentence summary of why the stock is trending
    /// - <c>cached</c>: whether this was served from cache
    /// - <c>generated_at</c>: when the explanation was generated
    /// - <c>model</c>: the language model that wrote the explanation
    /// </para>
    /// </remarks>
    public Task<StockExplanationResponse> GetStockExplanation(GetStockExplanationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/reddit/stocks/v1/stock/{ticker}/explain"),
            [new TemplateParam("ticker", request.Ticker)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StockExplanationResponse>(),
            GetStockExplanationError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RedditRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStockRawMentionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw mention rows for a specific stock ticker within the live raw-data retention window.
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// <b>Use this endpoint when you need:</b>
    /// - post/comment-level snippets
    /// - original timestamps
    /// - inherited-context filtering
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - Use <c>from</c> and <c>to</c> for explicit UTC date windows
    /// - Results are ordered newest first and support deterministic <c>offset</c> + <c>limit</c> pagination
    /// - <c>include_inherited=false</c> by default
    /// - empty result sets return <c>200</c> with <c>results=[]</c>
    /// </para>
    /// </remarks>
    public Task<RedditRawMentionsResponse> GetStockRawMentions(GetStockRawMentionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/reddit/stocks/v1/stock/{ticker}/mentions"),
            [new TemplateParam("ticker", request.Ticker)],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("include_inherited", request.IncludeInherited),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RedditRawMentionsResponse>(),
            GetStockRawMentionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stock sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="StockSentiment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetStockSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the Reddit report for one stock ticker.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized Reddit activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>, <c>positive_count</c>, <c>negative_count</c>, <c>neutral_count</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>daily_trend</c>: daily Reddit activity and sentiment values
    /// - <c>top_mentions</c>: top explicit Reddit mentions from the selected period, ranked by upvotes
    /// - <c>top_subreddits</c>: top subreddit contributors by attributed mention count
    /// </para>
    /// <para>
    /// Use raw <c>/mentions</c> without <c>include_inherited</c> for explicit-only rows.
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the ticker is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// ticker is unsupported.
    /// </para>
    /// </remarks>
    public Task<StockSentiment> GetStockSentiment(GetStockSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/stock/{ticker}"),
            [new TemplateParam("ticker", request.Ticker)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<StockSentiment>(),
            GetStockSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TrendingCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrendingCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the countries with the strongest aggregated Reddit stock discussion in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the country result
    /// - <c>trend_history</c>: independent daily country buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period <c>buzz_score</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TrendingCountry>> GetTrendingCountries(GetTrendingCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/trending/countries"),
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
            JsonResponse.Create<IReadOnlyList<TrendingCountry>>(),
            GetTrendingCountriesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending sectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TrendingSector"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrendingSectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the sectors with the strongest aggregated Reddit stock discussion in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>mentions</c>, <c>unique_tickers</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the sector result
    /// - <c>trend_history</c>: independent daily sector buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period <c>buzz_score</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TrendingSector>> GetTrendingSectors(GetTrendingSectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/trending/sectors"),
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
            JsonResponse.Create<IReadOnlyList<TrendingSector>>(),
            GetTrendingSectorsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TrendingStock"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrendingStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the Reddit stocks with the strongest discussion activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<TrendingStock>> GetTrendingStocks(GetTrendingStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/trending"),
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
            JsonResponse.Create<IReadOnlyList<TrendingStock>>(),
            GetTrendingStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search stocks by ticker, company name or alias. Results prioritize match relevance first (exact ticker matches, then prefixes, then name/alias matches) and include a compact summary block for the last 7 UTC calendar days. Summary mentions include inherited thread-context mentions; use raw /mentions without include_inherited for explicit-only rows.
    /// </remarks>
    public Task<SearchResponse> SearchStocks(SearchStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SearchResponse>(),
            SearchStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
