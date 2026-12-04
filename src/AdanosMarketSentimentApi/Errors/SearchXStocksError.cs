using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class SearchXStocksError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422SearchxstocksSearchXStocks> _response422SearchxstocksSearchXStocksValue;

    private SearchXStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422SearchxstocksSearchXStocks> response422SearchxstocksSearchXStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422SearchxstocksSearchXStocksValue = response422SearchxstocksSearchXStocksValue;
    }

    private static SearchXStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchXStocksError AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchXStocksError AsResponse422SearchxstocksSearchXStocks(Response422SearchxstocksSearchXStocks value) =>
        new(default, default, Optional<Response422SearchxstocksSearchXStocks>.Some(value), default);

    private static SearchXStocksError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422SearchxstocksSearchXStocks([NotNullWhen(true)] out Response422SearchxstocksSearchXStocks? value) =>
        _response422SearchxstocksSearchXStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422SearchxstocksSearchXStocks, TResult> onResponse422SearchxstocksSearchXStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422SearchxstocksSearchXStocks(
                out var response422SearchxstocksSearchXStocksValue) => onResponse422SearchxstocksSearchXStocks(
                response422SearchxstocksSearchXStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchXStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422SearchxstocksSearchXStocks> onResponse422SearchxstocksSearchXStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422SearchxstocksSearchXStocks(
            out var response422SearchxstocksSearchXStocksValue)) onResponse422SearchxstocksSearchXStocks(
            response422SearchxstocksSearchXStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchXStocksError)} holds no value.");
    }

    private static Task<SearchXStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422SearchxstocksSearchXStocks>().As(AsResponse422SearchxstocksSearchXStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchXStocksError> Response { get; } = new(Create);
}
