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

    private readonly Optional<Response422Searchpolymarketstocks1> _response422Searchpolymarketstocks1Value;

    private SearchPolymarketStocksError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422Searchpolymarketstocks1> response422Searchpolymarketstocks1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422Searchpolymarketstocks1Value = response422Searchpolymarketstocks1Value;
    }

    private static SearchPolymarketStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchPolymarketStocksError AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchPolymarketStocksError AsResponse422Searchpolymarketstocks1(Response422Searchpolymarketstocks1 value) =>
        new(default, default, Optional<Response422Searchpolymarketstocks1>.Some(value), default);

    private static SearchPolymarketStocksError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422Searchpolymarketstocks1([NotNullWhen(true)] out Response422Searchpolymarketstocks1? value) =>
        _response422Searchpolymarketstocks1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422Searchpolymarketstocks1, TResult> onResponse422Searchpolymarketstocks1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422Searchpolymarketstocks1(
                out var response422Searchpolymarketstocks1Value) => onResponse422Searchpolymarketstocks1(
                response422Searchpolymarketstocks1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchPolymarketStocksError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422Searchpolymarketstocks1> onResponse422Searchpolymarketstocks1,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422Searchpolymarketstocks1(
            out var response422Searchpolymarketstocks1Value)) onResponse422Searchpolymarketstocks1(
            response422Searchpolymarketstocks1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchPolymarketStocksError)} holds no value.");
    }

    private static Task<SearchPolymarketStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422Searchpolymarketstocks1>().As(AsResponse422Searchpolymarketstocks1),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchPolymarketStocksError> Response { get; } = new(Create);
}
