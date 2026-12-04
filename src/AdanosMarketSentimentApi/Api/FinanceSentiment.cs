using System;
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
using AdanosMarketSentimentApi.Requests.FinanceSentiment;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Scores the sentiment of financial text you send, such as a headline or a sentence about a company. Uses Adanos News Sentiment 5.5. Professional plan.
/// </summary>
public sealed class FinanceSentiment
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal FinanceSentiment(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Analyze finance sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SentimentAnalyzeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyzeSentimentTextError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// Analyze a single financial or trading text using the Adanos finance-tuned sentiment engine.
    /// </para>
    /// </remarks>
    public Task<SentimentAnalyzeResponse> AnalyzeSentimentText(AnalyzeSentimentTextRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/analyze"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SentimentAnalyzeResponse>(),
            AnalyzeSentimentTextError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Analyze finance sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SentimentAnalyzeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyzeSentimentText1Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// Returns the sentiment of one financial text, such as a news headline or a sentence about a company. Pass <c>target</c> (for example <c>Apple</c> or <c>AAPL</c>) to get the sentiment for that company. Scored by Adanos News Sentiment 5.5, our own model built for financial news.
    /// </para>
    /// </remarks>
    public Task<SentimentAnalyzeResponse> AnalyzeSentimentText1(AnalyzeSentimentText1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/sentiment/v1/analyze"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SentimentAnalyzeResponse>(),
            AnalyzeSentimentText1Error.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
