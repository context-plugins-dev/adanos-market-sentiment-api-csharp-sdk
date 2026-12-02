using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422Getnewsstockmentions1> _response422Getnewsstockmentions1Value;

    private GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422Getnewsstockmentions1> response422Getnewsstockmentions1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422Getnewsstockmentions1Value = response422Getnewsstockmentions1Value;
    }

    private static GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError AsResponse422Getnewsstockmentions1(Response422Getnewsstockmentions1 value) =>
        new(default, default, default, Optional<Response422Getnewsstockmentions1>.Some(value), default);

    private static GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422Getnewsstockmentions1([NotNullWhen(true)] out Response422Getnewsstockmentions1? value) =>
        _response422Getnewsstockmentions1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422Getnewsstockmentions1, TResult> onResponse422Getnewsstockmentions1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422Getnewsstockmentions1(
                out var response422Getnewsstockmentions1Value) => onResponse422Getnewsstockmentions1(
                response422Getnewsstockmentions1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422Getnewsstockmentions1> onResponse422Getnewsstockmentions1,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422Getnewsstockmentions1(
            out var response422Getnewsstockmentions1Value)) onResponse422Getnewsstockmentions1(
            response422Getnewsstockmentions1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError)} holds no value.");
    }

    private static Task<GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422Getnewsstockmentions1>().As(AsResponse422Getnewsstockmentions1),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError> Response { get; } = new(
        Create);
}
