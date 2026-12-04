using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetNewsStockSentimentError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetnewsstocksentimentGetNewsStockSentiment> _response422GetnewsstocksentimentGetNewsStockSentimentValue;

    private readonly Optional<UnsupportedAssetError> _unsupportedAssetErrorValue;

    private GetNewsStockSentimentError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetnewsstocksentimentGetNewsStockSentiment> response422GetnewsstocksentimentGetNewsStockSentimentValue,
        Optional<UnsupportedAssetError> unsupportedAssetErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetnewsstocksentimentGetNewsStockSentimentValue =
            response422GetnewsstocksentimentGetNewsStockSentimentValue;
        _unsupportedAssetErrorValue = unsupportedAssetErrorValue;
    }

    private static GetNewsStockSentimentError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default, default);

    private static GetNewsStockSentimentError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default, default);

    private static GetNewsStockSentimentError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default, default);

    private static GetNewsStockSentimentError AsResponse422GetnewsstocksentimentGetNewsStockSentiment(Response422GetnewsstocksentimentGetNewsStockSentiment value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetnewsstocksentimentGetNewsStockSentiment>.Some(value),
            default,
            default);

    private static GetNewsStockSentimentError AsUnsupportedAssetError(UnsupportedAssetError value) =>
        new(default, default, default, default, Optional<UnsupportedAssetError>.Some(value), default);

    private static GetNewsStockSentimentError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetnewsstocksentimentGetNewsStockSentiment([NotNullWhen(true)] out Response422GetnewsstocksentimentGetNewsStockSentiment? value) =>
        _response422GetnewsstocksentimentGetNewsStockSentimentValue.TryGetValue(out value);

    public bool TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value) =>
        _unsupportedAssetErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetnewsstocksentimentGetNewsStockSentiment, TResult> onResponse422GetnewsstocksentimentGetNewsStockSentiment,
        Func<UnsupportedAssetError, TResult> onUnsupportedAssetError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetnewsstocksentimentGetNewsStockSentiment(
                out var response422GetnewsstocksentimentGetNewsStockSentimentValue) => onResponse422GetnewsstocksentimentGetNewsStockSentiment(
                response422GetnewsstocksentimentGetNewsStockSentimentValue),
            _ when TryGetUnsupportedAssetError(out var unsupportedAssetErrorValue) => onUnsupportedAssetError(
                unsupportedAssetErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetNewsStockSentimentError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetnewsstocksentimentGetNewsStockSentiment> onResponse422GetnewsstocksentimentGetNewsStockSentiment,
        Action<UnsupportedAssetError> onUnsupportedAssetError,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetnewsstocksentimentGetNewsStockSentiment(
            out var response422GetnewsstocksentimentGetNewsStockSentimentValue)) onResponse422GetnewsstocksentimentGetNewsStockSentiment(
            response422GetnewsstocksentimentGetNewsStockSentimentValue);
        else if (TryGetUnsupportedAssetError(out var unsupportedAssetErrorValue)) onUnsupportedAssetError(
            unsupportedAssetErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetNewsStockSentimentError)} holds no value.");
    }

    private static Task<GetNewsStockSentimentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            404 => response.Json<UnsupportedAssetError>().As(AsUnsupportedAssetError),
            422 => response.Json<Response422GetnewsstocksentimentGetNewsStockSentiment>().As(
                AsResponse422GetnewsstocksentimentGetNewsStockSentiment),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetNewsStockSentimentError> Response { get; } = new(Create);
}
