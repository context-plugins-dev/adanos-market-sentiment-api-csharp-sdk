using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class SearchStocksError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422SearchstocksSearchStocks> _response422SearchstocksSearchStocksValue;

    private SearchStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422SearchstocksSearchStocks> response422SearchstocksSearchStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422SearchstocksSearchStocksValue = response422SearchstocksSearchStocksValue;
    }

    private static SearchStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchStocksError AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchStocksError AsResponse422SearchstocksSearchStocks(Response422SearchstocksSearchStocks value) =>
        new(default, default, Optional<Response422SearchstocksSearchStocks>.Some(value), default);

    private static SearchStocksError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422SearchstocksSearchStocks([NotNullWhen(true)] out Response422SearchstocksSearchStocks? value) =>
        _response422SearchstocksSearchStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422SearchstocksSearchStocks, TResult> onResponse422SearchstocksSearchStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422SearchstocksSearchStocks(
                out var response422SearchstocksSearchStocksValue) => onResponse422SearchstocksSearchStocks(
                response422SearchstocksSearchStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422SearchstocksSearchStocks> onResponse422SearchstocksSearchStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422SearchstocksSearchStocks(
            out var response422SearchstocksSearchStocksValue)) onResponse422SearchstocksSearchStocks(
            response422SearchstocksSearchStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchStocksError)} holds no value.");
    }

    private static Task<SearchStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422SearchstocksSearchStocks>().As(AsResponse422SearchstocksSearchStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchStocksError> Response { get; } = new(Create);
}
