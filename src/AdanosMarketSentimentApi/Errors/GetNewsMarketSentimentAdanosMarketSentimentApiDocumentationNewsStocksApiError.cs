using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422Getnewsmarketsentiment1> _response422Getnewsmarketsentiment1Value;

    private GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422Getnewsmarketsentiment1> response422Getnewsmarketsentiment1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422Getnewsmarketsentiment1Value = response422Getnewsmarketsentiment1Value;
    }

    private static GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError AsResponse422Getnewsmarketsentiment1(Response422Getnewsmarketsentiment1 value) =>
        new(default, default, default, Optional<Response422Getnewsmarketsentiment1>.Some(value), default);

    private static GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422Getnewsmarketsentiment1([NotNullWhen(true)] out Response422Getnewsmarketsentiment1? value) =>
        _response422Getnewsmarketsentiment1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422Getnewsmarketsentiment1, TResult> onResponse422Getnewsmarketsentiment1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422Getnewsmarketsentiment1(
                out var response422Getnewsmarketsentiment1Value) => onResponse422Getnewsmarketsentiment1(
                response422Getnewsmarketsentiment1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422Getnewsmarketsentiment1> onResponse422Getnewsmarketsentiment1,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422Getnewsmarketsentiment1(
            out var response422Getnewsmarketsentiment1Value)) onResponse422Getnewsmarketsentiment1(
            response422Getnewsmarketsentiment1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError)} holds no value.");
    }

    private static Task<GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422Getnewsmarketsentiment1>().As(AsResponse422Getnewsmarketsentiment1),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError> Response { get; } = new(
        Create);
}
