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
using AdanosMarketSentimentApi.Requests.RedditCrypto;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Token discussion from posts and comments in crypto subreddits. It mirrors Reddit Stocks, with <c>/token/{symbol}</c> in place of <c>/stock/{ticker}</c> and without the sector, country and AI explanation endpoints.
/// </summary>
public sealed class RedditCrypto
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal RedditCrypto(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Compare tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareRedditCryptoTokensError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 crypto symbols side by side over the same UTC calendar-day period.
    /// <para>
    /// Use it for watchlists: one compact row per symbol.
    /// Results are sorted by <c>buzz_score</c> descending and include attributed <c>mentions</c>, <c>trend</c>, <c>trend_history</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c> and <c>total_upvotes</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// Each requested symbol gets one row. Symbols without activity in the period, including unsupported ones, return zeroed metrics. Unsupported symbols have no name; use <c>/search</c> to check support.
    /// </para>
    /// </remarks>
    public Task<CryptoCompareResponse> CompareRedditCryptoTokens(CompareRedditCryptoTokensRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/compare"),
            [],
            [new Param("symbols", request.Symbols), new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoCompareResponse>(),
            CompareRedditCryptoTokensError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Compare tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 crypto symbols side by side over the same UTC calendar-day period.
    /// <para>
    /// Use it when you already know the symbols and want a compact ranked table instead of full detail reports.
    /// Results are sorted by <c>buzz_score</c> descending and include attributed <c>mentions</c>, <c>trend</c>, <c>trend_history</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c> and <c>total_upvotes</c>.
    /// <c>trend</c> is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// </remarks>
    public Task<CryptoCompareResponse> CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi(CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/compare"),
            [],
            [
                new Param("symbols", request.Symbols),
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoCompareResponse>(),
            CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoMarketSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one reading for all Reddit crypto discussion: overall buzz, sentiment split, activity trend, breadth and the <c>drivers</c> behind it, ranked by <c>buzz_score</c>.
    /// <para>
    /// Here <c>buzz_score</c> compares overall Reddit crypto discussion with its own trailing 90-day baseline:
    /// - around <c>50</c> = normal Reddit crypto activity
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
    public Task<CryptoMarketSentimentResponse> GetRedditCryptoMarketSentiment(GetRedditCryptoMarketSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/market-sentiment"),
            [],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoMarketSentimentResponse>(),
            GetRedditCryptoMarketSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market Sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the service-level Reddit Crypto market sentiment snapshot across all tracked assets when you want a single Reddit-Crypto-wide market state instead of per-asset rankings.
    /// It includes service-wide buzz, sentiment split, activity trend, breadth metrics and the top drivers by current <c>buzz_score</c>.
    /// <para>
    /// <c>buzz_score</c> here means relative Reddit Crypto market heat, not pure bullishness.
    /// It measures how hot overall Reddit crypto discussion is versus Reddit Crypto's own trailing 90-day baseline:
    /// - around <c>50</c> = normal Reddit crypto activity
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
    public Task<CryptoMarketSentimentResponse> GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request,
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
            JsonResponse.Create<CryptoMarketSentimentResponse>(),
            GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dataset statistics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns high-level Reddit Crypto dataset coverage metrics.
    /// <para>
    /// Includes:
    /// - total mention rows stored
    /// - number of distinct tracked symbols with data, exposed as <c>unique_tokens</c>
    /// - today's UTC mention and distinct symbol counts, exposed as <c>unique_tokens_today</c>
    /// - number of supported symbols, exposed as <c>supported_tokens</c>
    /// </para>
    /// </remarks>
    public Task<CryptoStatsResponse> GetRedditCryptoStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoStatsResponse>(),
            GetRedditCryptoStatsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Token sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoTokenSentiment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTokenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the Reddit report for one crypto symbol.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized Reddit activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>daily_trend</c>: daily Reddit activity and sentiment values
    /// - <c>top_mentions</c>: representative high-engagement Reddit posts or comments from the selected period
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the symbol is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// symbol is unsupported.
    /// </para>
    /// </remarks>
    public Task<CryptoTokenSentiment> GetRedditCryptoToken(GetRedditCryptoTokenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/token/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoTokenSentiment>(),
            GetRedditCryptoTokenError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTokenMentionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw Reddit mention rows for a specific crypto symbol within the live raw-data retention window.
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
    public Task<CryptoRawMentionsResponse> GetRedditCryptoTokenMentions(GetRedditCryptoTokenMentionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/reddit/crypto/v1/token/{symbol}/mentions"),
            [new TemplateParam("symbol", request.Symbol)],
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
            JsonResponse.Create<CryptoRawMentionsResponse>(),
            GetRedditCryptoTokenMentionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw Mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw Reddit mention rows for a specific crypto symbol within the live raw-data retention window.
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
    public Task<CryptoRawMentionsResponse> GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/token/{symbol}/mentions"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("include_inherited", request.IncludeInherited),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoRawMentionsResponse>(),
            GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Token Sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoTokenSentiment"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the detailed Reddit report for one crypto symbol.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized Reddit activity score for the selected period
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>daily_trend</c>: daily Reddit activity and sentiment values
    /// - <c>top_mentions</c>: representative high-engagement Reddit posts or comments from the selected period
    /// </para>
    /// <para>
    /// Returns <c>200</c> with <c>found: false</c> when the symbol is supported but this service
    /// has no qualifying data in the requested window. Returns <c>404</c> only when the
    /// symbol is unsupported.
    /// </para>
    /// </remarks>
    public Task<CryptoTokenSentiment> GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/token/{symbol}"),
            [new TemplateParam("symbol", request.Symbol)],
            [
                new Param("from", request.From?.ToDate()),
                new Param("to", request.To?.ToDate()),
                new Param("days", request.Days),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoTokenSentiment>(),
            GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="CryptoTrendingToken"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTrendingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the crypto assets with the strongest Reddit discussion activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<CryptoTrendingToken>> GetRedditCryptoTrending(GetRedditCryptoTrendingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/trending"),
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
            JsonResponse.Create<IReadOnlyList<CryptoTrendingToken>>(),
            GetRedditCryptoTrendingError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="CryptoTrendingToken"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the crypto assets with the strongest Reddit discussion activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: directional sentiment signals
    /// - <c>mentions</c>, <c>unique_posts</c>, <c>subreddit_count</c>, <c>total_upvotes</c>: attributed volume and engagement signals, including inherited thread-context mentions
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period <c>buzz_score</c>; missing days are <c>0.0</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<CryptoTrendingToken>> GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request,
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
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<CryptoTrendingToken>>(),
            GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRedditCryptoError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search known crypto assets by symbol, name or alias. Results prioritize exact symbol matches first, then prefixes, then name/alias matches and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// Summary <c>mentions</c> includes inherited thread-context mentions.
    /// </remarks>
    public Task<CryptoSearchResponse> SearchRedditCrypto(SearchRedditCryptoRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoSearchResponse>(),
            SearchRedditCryptoError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search tokens
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchRedditCrypto1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search known crypto assets by symbol, name or alias. Results prioritize exact symbol matches first, then prefixes, then name/alias matches and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// Summary <c>mentions</c> includes inherited thread-context mentions.
    /// </remarks>
    public Task<CryptoSearchResponse> SearchRedditCrypto1(SearchRedditCrypto1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoSearchResponse>(),
            SearchRedditCrypto1Error.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
