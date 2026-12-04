using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetXStockRawMentionsError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetxstockrawmentionsGetXStockRawMentions> _response422GetxstockrawmentionsGetXStockRawMentionsValue;

    private GetXStockRawMentionsError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetxstockrawmentionsGetXStockRawMentions> response422GetxstockrawmentionsGetXStockRawMentionsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetxstockrawmentionsGetXStockRawMentionsValue =
            response422GetxstockrawmentionsGetXStockRawMentionsValue;
    }

    private static GetXStockRawMentionsError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetXStockRawMentionsError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetXStockRawMentionsError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetXStockRawMentionsError AsResponse422GetxstockrawmentionsGetXStockRawMentions(Response422GetxstockrawmentionsGetXStockRawMentions value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetxstockrawmentionsGetXStockRawMentions>.Some(value),
            default);

    private static GetXStockRawMentionsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetxstockrawmentionsGetXStockRawMentions([NotNullWhen(true)] out Response422GetxstockrawmentionsGetXStockRawMentions? value) =>
        _response422GetxstockrawmentionsGetXStockRawMentionsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetxstockrawmentionsGetXStockRawMentions, TResult> onResponse422GetxstockrawmentionsGetXStockRawMentions,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetxstockrawmentionsGetXStockRawMentions(
                out var response422GetxstockrawmentionsGetXStockRawMentionsValue) => onResponse422GetxstockrawmentionsGetXStockRawMentions(
                response422GetxstockrawmentionsGetXStockRawMentionsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetXStockRawMentionsError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetxstockrawmentionsGetXStockRawMentions> onResponse422GetxstockrawmentionsGetXStockRawMentions,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetxstockrawmentionsGetXStockRawMentions(
            out var response422GetxstockrawmentionsGetXStockRawMentionsValue)) onResponse422GetxstockrawmentionsGetXStockRawMentions(
            response422GetxstockrawmentionsGetXStockRawMentionsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetXStockRawMentionsError)} holds no value.");
    }

    private static Task<GetXStockRawMentionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetxstockrawmentionsGetXStockRawMentions>().As(
                AsResponse422GetxstockrawmentionsGetXStockRawMentions),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetXStockRawMentionsError> Response { get; } = new(Create);
}
