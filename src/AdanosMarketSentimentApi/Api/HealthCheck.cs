using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Authentication;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Exceptions;
using AdanosMarketSentimentApi.Core.Request;
using AdanosMarketSentimentApi.Core.Response;
using AdanosMarketSentimentApi.Errors;
using AdanosMarketSentimentApi.Models;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Public status endpoints. No API key needed. Each one reports whether its platform is collecting data and when it last did.
/// </summary>
public sealed class HealthCheck
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal HealthCheck(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Reddit Stocks health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shows whether Reddit Stocks data collection is running and when it last ran. No API key needed.
    /// <para>
    /// <c>scheduler.last_scrape</c> is the time of the most recent collection. For data, use <c>/trending</c>, <c>/stock/{ticker}</c> or <c>/search</c>.
    /// </para>
    /// </remarks>
    public Task<HealthResponse> GetHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/stocks/v1/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="HealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shows whether News data collection is running and when it last ran. No API key needed.
    /// <para>
    /// <c>scheduler.last_scrape</c> is the time of the most recent collection. For data, use <c>/trending</c>, <c>/stock/{ticker}</c> or <c>/search</c>.
    /// </para>
    /// </remarks>
    public Task<HealthResponse> GetNewsHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/news/stocks/v1/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<HealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Polymarket health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketHealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shows whether Polymarket data collection is running and when it last ran. No API key needed.
    /// <para>
    /// <c>scheduler.last_scrape</c> is the time of the most recent collection. For data, use <c>/trending</c>, <c>/stock/{ticker}</c> or <c>/search</c>.
    /// </para>
    /// </remarks>
    public Task<PolymarketHealthResponse> GetPolymarketHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketHealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Reddit Crypto health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CryptoHealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shows whether Reddit Crypto data collection is running and when it last ran. No API key needed.
    /// <para>
    /// <c>scheduler.last_scrape</c> is the time of the most recent collection. For data, use <c>/trending</c>, <c>/token/{symbol}</c> or <c>/search</c>.
    /// </para>
    /// </remarks>
    public Task<CryptoHealthResponse> GetRedditCryptoHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/reddit/crypto/v1/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CryptoHealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// API health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RootHealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetRootHealthError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Checks the database and data collection for every platform in one call.
    /// <para>
    /// No API key needed. This check is slower than the per-platform <c>/health</c>
    /// endpoints, so poll those for routine monitoring.
    /// </para>
    /// </remarks>
    public Task<RootHealthResponse> GetRootHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RootHealthResponse>(),
            GetRootHealthError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// X/Twitter health
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="XHealthResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Shows whether X/Twitter data collection is running and when it last ran. No API key needed.
    /// <para>
    /// <c>scheduler.last_scrape</c> is the time of the most recent collection. For data, use <c>/trending</c>, <c>/stock/{ticker}</c> or <c>/search</c>.
    /// </para>
    /// </remarks>
    public Task<XHealthResponse> GetXHealth(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/x/stocks/v1/health"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<XHealthResponse>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
