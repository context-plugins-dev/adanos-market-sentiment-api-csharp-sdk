using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class CompareXStocksError : ApiError
{
    private readonly Optional<CompareLimitError> _compareLimitErrorValue;

    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422Comparexstocks1> _response422Comparexstocks1Value;

    private CompareXStocksError(Optional<CompareLimitError> compareLimitErrorValue,
        Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422Comparexstocks1> response422Comparexstocks1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _compareLimitErrorValue = compareLimitErrorValue;
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422Comparexstocks1Value = response422Comparexstocks1Value;
    }

    private static CompareXStocksError AsCompareLimitError(CompareLimitError value) =>
        new(Optional<CompareLimitError>.Some(value), default, default, default, default, default);

    private static CompareXStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(default, Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static CompareXStocksError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static CompareXStocksError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static CompareXStocksError AsResponse422Comparexstocks1(Response422Comparexstocks1 value) =>
        new(default, default, default, default, Optional<Response422Comparexstocks1>.Some(value), default);

    private static CompareXStocksError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value) =>
        _compareLimitErrorValue.TryGetValue(out value);

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422Comparexstocks1([NotNullWhen(true)] out Response422Comparexstocks1? value) =>
        _response422Comparexstocks1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<CompareLimitError, TResult> onCompareLimitError,
        Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422Comparexstocks1, TResult> onResponse422Comparexstocks1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCompareLimitError(out var compareLimitErrorValue) => onCompareLimitError(
                compareLimitErrorValue),
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422Comparexstocks1(
                out var response422Comparexstocks1Value) => onResponse422Comparexstocks1(
                response422Comparexstocks1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CompareXStocksError)} holds no value.")
        };

    public void Match(Action<CompareLimitError> onCompareLimitError,
        Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422Comparexstocks1> onResponse422Comparexstocks1,
        Action<RawError> otherwise)
    {
        if (TryGetCompareLimitError(out var compareLimitErrorValue)) onCompareLimitError(compareLimitErrorValue);
        else if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(
            errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422Comparexstocks1(
            out var response422Comparexstocks1Value)) onResponse422Comparexstocks1(response422Comparexstocks1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CompareXStocksError)} holds no value.");
    }

    private static Task<CompareXStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CompareLimitError>().As(AsCompareLimitError),
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422Comparexstocks1>().As(AsResponse422Comparexstocks1),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CompareXStocksError> Response { get; } = new(Create);
}
