using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetXStockExplanationError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetxstockexplanationGetXStockExplanation> _response422GetxstockexplanationGetXStockExplanationValue;

    private GetXStockExplanationError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetxstockexplanationGetXStockExplanation> response422GetxstockexplanationGetXStockExplanationValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _jsonElementValue = jsonElementValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetxstockexplanationGetXStockExplanationValue =
            response422GetxstockexplanationGetXStockExplanationValue;
    }

    private static GetXStockExplanationError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default, default);

    private static GetXStockExplanationError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default, default);

    private static GetXStockExplanationError AsJsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default, default, default);

    private static GetXStockExplanationError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetXStockExplanationError AsResponse422GetxstockexplanationGetXStockExplanation(Response422GetxstockexplanationGetXStockExplanation value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<Response422GetxstockexplanationGetXStockExplanation>.Some(value),
            default);

    private static GetXStockExplanationError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetxstockexplanationGetXStockExplanation([NotNullWhen(true)] out Response422GetxstockexplanationGetXStockExplanation? value) =>
        _response422GetxstockexplanationGetXStockExplanationValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<JsonElement, TResult> onJsonElement,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetxstockexplanationGetXStockExplanation, TResult> onResponse422GetxstockexplanationGetXStockExplanation,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetxstockexplanationGetXStockExplanation(
                out var response422GetxstockexplanationGetXStockExplanationValue) => onResponse422GetxstockexplanationGetXStockExplanation(
                response422GetxstockexplanationGetXStockExplanationValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetXStockExplanationError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<JsonElement> onJsonElement,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetxstockexplanationGetXStockExplanation> onResponse422GetxstockexplanationGetXStockExplanation,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetxstockexplanationGetXStockExplanation(
            out var response422GetxstockexplanationGetXStockExplanationValue)) onResponse422GetxstockexplanationGetXStockExplanation(
            response422GetxstockexplanationGetXStockExplanationValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetXStockExplanationError)} holds no value.");
    }

    private static Task<GetXStockExplanationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetxstockexplanationGetXStockExplanation>().As(
                AsResponse422GetxstockexplanationGetXStockExplanation),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            503 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetXStockExplanationError> Response { get; } = new(Create);
}
