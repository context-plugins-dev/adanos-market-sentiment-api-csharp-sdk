using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetNewsStockExplanation1Error : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetnewsstockexplanationGetNewsStockExplanation> _response422GetnewsstockexplanationGetNewsStockExplanationValue;

    private GetNewsStockExplanation1Error(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetnewsstockexplanationGetNewsStockExplanation> response422GetnewsstockexplanationGetNewsStockExplanationValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _jsonElementValue = jsonElementValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetnewsstockexplanationGetNewsStockExplanationValue =
            response422GetnewsstockexplanationGetNewsStockExplanationValue;
    }

    private static GetNewsStockExplanation1Error AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default, default);

    private static GetNewsStockExplanation1Error AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default, default);

    private static GetNewsStockExplanation1Error AsJsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default, default, default);

    private static GetNewsStockExplanation1Error AsRateLimitError(RateLimitError value) =>
        new(default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetNewsStockExplanation1Error AsResponse422GetnewsstockexplanationGetNewsStockExplanation(Response422GetnewsstockexplanationGetNewsStockExplanation value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<Response422GetnewsstockexplanationGetNewsStockExplanation>.Some(value),
            default);

    private static GetNewsStockExplanation1Error AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetnewsstockexplanationGetNewsStockExplanation([NotNullWhen(true)] out Response422GetnewsstockexplanationGetNewsStockExplanation? value) =>
        _response422GetnewsstockexplanationGetNewsStockExplanationValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<JsonElement, TResult> onJsonElement,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetnewsstockexplanationGetNewsStockExplanation, TResult> onResponse422GetnewsstockexplanationGetNewsStockExplanation,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetnewsstockexplanationGetNewsStockExplanation(
                out var response422GetnewsstockexplanationGetNewsStockExplanationValue) => onResponse422GetnewsstockexplanationGetNewsStockExplanation(
                response422GetnewsstockexplanationGetNewsStockExplanationValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetNewsStockExplanation1Error)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<JsonElement> onJsonElement,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetnewsstockexplanationGetNewsStockExplanation> onResponse422GetnewsstockexplanationGetNewsStockExplanation,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetnewsstockexplanationGetNewsStockExplanation(
            out var response422GetnewsstockexplanationGetNewsStockExplanationValue)) onResponse422GetnewsstockexplanationGetNewsStockExplanation(
            response422GetnewsstockexplanationGetNewsStockExplanationValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetNewsStockExplanation1Error)} holds no value.");
    }

    private static Task<GetNewsStockExplanation1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetnewsstockexplanationGetNewsStockExplanation>().As(
                AsResponse422GetnewsstockexplanationGetNewsStockExplanation),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            503 => response.Json<JsonElement>().As(AsJsonElement),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetNewsStockExplanation1Error> Response { get; } = new(Create);
}
