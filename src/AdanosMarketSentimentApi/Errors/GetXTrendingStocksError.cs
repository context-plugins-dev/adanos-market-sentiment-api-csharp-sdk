using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetXTrendingStocksError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetxtrendingstocksGetXTrendingStocks> _response422GetxtrendingstocksGetXTrendingStocksValue;

    private GetXTrendingStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetxtrendingstocksGetXTrendingStocks> response422GetxtrendingstocksGetXTrendingStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetxtrendingstocksGetXTrendingStocksValue = response422GetxtrendingstocksGetXTrendingStocksValue;
    }

    private static GetXTrendingStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetXTrendingStocksError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetXTrendingStocksError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetXTrendingStocksError AsResponse422GetxtrendingstocksGetXTrendingStocks(Response422GetxtrendingstocksGetXTrendingStocks value) =>
        new(default, default, default, Optional<Response422GetxtrendingstocksGetXTrendingStocks>.Some(value), default);

    private static GetXTrendingStocksError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetxtrendingstocksGetXTrendingStocks([NotNullWhen(true)] out Response422GetxtrendingstocksGetXTrendingStocks? value) =>
        _response422GetxtrendingstocksGetXTrendingStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetxtrendingstocksGetXTrendingStocks, TResult> onResponse422GetxtrendingstocksGetXTrendingStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetxtrendingstocksGetXTrendingStocks(
                out var response422GetxtrendingstocksGetXTrendingStocksValue) => onResponse422GetxtrendingstocksGetXTrendingStocks(
                response422GetxtrendingstocksGetXTrendingStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetXTrendingStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetxtrendingstocksGetXTrendingStocks> onResponse422GetxtrendingstocksGetXTrendingStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetxtrendingstocksGetXTrendingStocks(
            out var response422GetxtrendingstocksGetXTrendingStocksValue)) onResponse422GetxtrendingstocksGetXTrendingStocks(
            response422GetxtrendingstocksGetXTrendingStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetXTrendingStocksError)} holds no value.");
    }

    private static Task<GetXTrendingStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetxtrendingstocksGetXTrendingStocks>().As(
                AsResponse422GetxtrendingstocksGetXTrendingStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetXTrendingStocksError> Response { get; } = new(Create);
}
