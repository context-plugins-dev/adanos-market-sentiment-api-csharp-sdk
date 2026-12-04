using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetPolymarketTrendingStocksError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks> _response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue;

    private GetPolymarketTrendingStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks> response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue =
            response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue;
    }

    private static GetPolymarketTrendingStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetPolymarketTrendingStocksError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetPolymarketTrendingStocksError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetPolymarketTrendingStocksError AsResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks(Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks>.Some(value),
            default);

    private static GetPolymarketTrendingStocksError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks([NotNullWhen(true)] out Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks? value) =>
        _response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks, TResult> onResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks(
                out var response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue) => onResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks(
                response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetPolymarketTrendingStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks> onResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks(
            out var response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue)) onResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks(
            response422GetpolymarkettrendingstocksGetPolymarketTrendingStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetPolymarketTrendingStocksError)} holds no value.");
    }

    private static Task<GetPolymarketTrendingStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetpolymarkettrendingstocksGetPolymarketTrendingStocks>().As(
                AsResponse422GetpolymarkettrendingstocksGetPolymarketTrendingStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetPolymarketTrendingStocksError> Response { get; } = new(Create);
}
