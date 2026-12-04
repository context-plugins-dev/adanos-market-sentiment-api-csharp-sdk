using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetRedditMarketSentimentError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetredditmarketsentimentGetRedditMarketSentiment> _response422GetredditmarketsentimentGetRedditMarketSentimentValue;

    private GetRedditMarketSentimentError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetredditmarketsentimentGetRedditMarketSentiment> response422GetredditmarketsentimentGetRedditMarketSentimentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetredditmarketsentimentGetRedditMarketSentimentValue =
            response422GetredditmarketsentimentGetRedditMarketSentimentValue;
    }

    private static GetRedditMarketSentimentError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetRedditMarketSentimentError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetRedditMarketSentimentError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetRedditMarketSentimentError AsResponse422GetredditmarketsentimentGetRedditMarketSentiment(Response422GetredditmarketsentimentGetRedditMarketSentiment value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetredditmarketsentimentGetRedditMarketSentiment>.Some(value),
            default);

    private static GetRedditMarketSentimentError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetredditmarketsentimentGetRedditMarketSentiment([NotNullWhen(true)] out Response422GetredditmarketsentimentGetRedditMarketSentiment? value) =>
        _response422GetredditmarketsentimentGetRedditMarketSentimentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetredditmarketsentimentGetRedditMarketSentiment, TResult> onResponse422GetredditmarketsentimentGetRedditMarketSentiment,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetredditmarketsentimentGetRedditMarketSentiment(
                out var response422GetredditmarketsentimentGetRedditMarketSentimentValue) => onResponse422GetredditmarketsentimentGetRedditMarketSentiment(
                response422GetredditmarketsentimentGetRedditMarketSentimentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetRedditMarketSentimentError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetredditmarketsentimentGetRedditMarketSentiment> onResponse422GetredditmarketsentimentGetRedditMarketSentiment,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetredditmarketsentimentGetRedditMarketSentiment(
            out var response422GetredditmarketsentimentGetRedditMarketSentimentValue)) onResponse422GetredditmarketsentimentGetRedditMarketSentiment(
            response422GetredditmarketsentimentGetRedditMarketSentimentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetRedditMarketSentimentError)} holds no value.");
    }

    private static Task<GetRedditMarketSentimentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetredditmarketsentimentGetRedditMarketSentiment>().As(
                AsResponse422GetredditmarketsentimentGetRedditMarketSentiment),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRedditMarketSentimentError> Response { get; } = new(Create);
}
