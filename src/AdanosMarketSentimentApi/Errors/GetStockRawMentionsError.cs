using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetStockRawMentionsError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetstockrawmentionsGetStockRawMentions> _response422GetstockrawmentionsGetStockRawMentionsValue;

    private GetStockRawMentionsError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetstockrawmentionsGetStockRawMentions> response422GetstockrawmentionsGetStockRawMentionsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetstockrawmentionsGetStockRawMentionsValue =
            response422GetstockrawmentionsGetStockRawMentionsValue;
    }

    private static GetStockRawMentionsError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetStockRawMentionsError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetStockRawMentionsError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetStockRawMentionsError AsResponse422GetstockrawmentionsGetStockRawMentions(Response422GetstockrawmentionsGetStockRawMentions value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetstockrawmentionsGetStockRawMentions>.Some(value),
            default);

    private static GetStockRawMentionsError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetstockrawmentionsGetStockRawMentions([NotNullWhen(true)] out Response422GetstockrawmentionsGetStockRawMentions? value) =>
        _response422GetstockrawmentionsGetStockRawMentionsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetstockrawmentionsGetStockRawMentions, TResult> onResponse422GetstockrawmentionsGetStockRawMentions,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetstockrawmentionsGetStockRawMentions(
                out var response422GetstockrawmentionsGetStockRawMentionsValue) => onResponse422GetstockrawmentionsGetStockRawMentions(
                response422GetstockrawmentionsGetStockRawMentionsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetStockRawMentionsError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetstockrawmentionsGetStockRawMentions> onResponse422GetstockrawmentionsGetStockRawMentions,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetstockrawmentionsGetStockRawMentions(
            out var response422GetstockrawmentionsGetStockRawMentionsValue)) onResponse422GetstockrawmentionsGetStockRawMentions(
            response422GetstockrawmentionsGetStockRawMentionsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetStockRawMentionsError)} holds no value.");
    }

    private static Task<GetStockRawMentionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetstockrawmentionsGetStockRawMentions>().As(
                AsResponse422GetstockrawmentionsGetStockRawMentions),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetStockRawMentionsError> Response { get; } = new(Create);
}
