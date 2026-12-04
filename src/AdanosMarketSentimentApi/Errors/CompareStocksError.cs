using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class CompareStocksError : ApiError
{
    private readonly Optional<CompareLimitError> _compareLimitErrorValue;

    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422ComparestocksCompareStocks> _response422ComparestocksCompareStocksValue;

    private CompareStocksError(Optional<CompareLimitError> compareLimitErrorValue,
        Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422ComparestocksCompareStocks> response422ComparestocksCompareStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _compareLimitErrorValue = compareLimitErrorValue;
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422ComparestocksCompareStocksValue = response422ComparestocksCompareStocksValue;
    }

    private static CompareStocksError AsCompareLimitError(CompareLimitError value) =>
        new(Optional<CompareLimitError>.Some(value), default, default, default, default, default);

    private static CompareStocksError AsErrorResponseModel(ErrorResponseModel value) =>
        new(default, Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static CompareStocksError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static CompareStocksError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static CompareStocksError AsResponse422ComparestocksCompareStocks(Response422ComparestocksCompareStocks value) =>
        new(default, default, default, default, Optional<Response422ComparestocksCompareStocks>.Some(value), default);

    private static CompareStocksError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value) =>
        _compareLimitErrorValue.TryGetValue(out value);

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422ComparestocksCompareStocks([NotNullWhen(true)] out Response422ComparestocksCompareStocks? value) =>
        _response422ComparestocksCompareStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CompareLimitError, TResult> onCompareLimitError,
        Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422ComparestocksCompareStocks, TResult> onResponse422ComparestocksCompareStocks,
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
            _ when TryGetResponse422ComparestocksCompareStocks(
                out var response422ComparestocksCompareStocksValue) => onResponse422ComparestocksCompareStocks(
                response422ComparestocksCompareStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CompareStocksError)} holds no value.")
        };

    public void Match(Action<CompareLimitError> onCompareLimitError,
        Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422ComparestocksCompareStocks> onResponse422ComparestocksCompareStocks,
        Action<RawError> otherwise)
    {
        if (TryGetCompareLimitError(out var compareLimitErrorValue)) onCompareLimitError(compareLimitErrorValue);
        else if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(
            errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422ComparestocksCompareStocks(
            out var response422ComparestocksCompareStocksValue)) onResponse422ComparestocksCompareStocks(
            response422ComparestocksCompareStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CompareStocksError)} holds no value.");
    }

    private static Task<CompareStocksError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<CompareLimitError>().As(AsCompareLimitError),
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422ComparestocksCompareStocks>().As(AsResponse422ComparestocksCompareStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CompareStocksError> Response { get; } = new(Create);
}
