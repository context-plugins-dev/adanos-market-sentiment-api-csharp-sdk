using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class SearchPolymarketStocksError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422SearchpolymarketstocksSearchPolymarketStocks> _response422SearchpolymarketstocksSearchPolymarketStocksValue;

    private SearchPolymarketStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422SearchpolymarketstocksSearchPolymarketStocks> response422SearchpolymarketstocksSearchPolymarketStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422SearchpolymarketstocksSearchPolymarketStocksValue =
            response422SearchpolymarketstocksSearchPolymarketStocksValue;
    }

    private static SearchPolymarketStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchPolymarketStocksError AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchPolymarketStocksError AsResponse422SearchpolymarketstocksSearchPolymarketStocks(Response422SearchpolymarketstocksSearchPolymarketStocks value) =>
        new(default, default, Optional<Response422SearchpolymarketstocksSearchPolymarketStocks>.Some(value), default);

    private static SearchPolymarketStocksError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422SearchpolymarketstocksSearchPolymarketStocks([NotNullWhen(true)] out Response422SearchpolymarketstocksSearchPolymarketStocks? value) =>
        _response422SearchpolymarketstocksSearchPolymarketStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422SearchpolymarketstocksSearchPolymarketStocks, TResult> onResponse422SearchpolymarketstocksSearchPolymarketStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422SearchpolymarketstocksSearchPolymarketStocks(
                out var response422SearchpolymarketstocksSearchPolymarketStocksValue) => onResponse422SearchpolymarketstocksSearchPolymarketStocks(
                response422SearchpolymarketstocksSearchPolymarketStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchPolymarketStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422SearchpolymarketstocksSearchPolymarketStocks> onResponse422SearchpolymarketstocksSearchPolymarketStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422SearchpolymarketstocksSearchPolymarketStocks(
            out var response422SearchpolymarketstocksSearchPolymarketStocksValue)) onResponse422SearchpolymarketstocksSearchPolymarketStocks(
            response422SearchpolymarketstocksSearchPolymarketStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchPolymarketStocksError)} holds no value.");
    }

    private static Task<SearchPolymarketStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422SearchpolymarketstocksSearchPolymarketStocks>().As(
                AsResponse422SearchpolymarketstocksSearchPolymarketStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchPolymarketStocksError> Response { get; } = new(Create);
}
