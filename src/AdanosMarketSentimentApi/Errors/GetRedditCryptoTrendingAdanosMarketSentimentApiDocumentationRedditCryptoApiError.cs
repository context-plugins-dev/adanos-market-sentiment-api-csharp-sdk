using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<JsonElement> _jsonElementValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetredditcryptotrendingGetRedditCryptoTrending> _response422GetredditcryptotrendingGetRedditCryptoTrendingValue;

    private GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<JsonElement> jsonElementValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetredditcryptotrendingGetRedditCryptoTrending> response422GetredditcryptotrendingGetRedditCryptoTrendingValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _jsonElementValue = jsonElementValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetredditcryptotrendingGetRedditCryptoTrendingValue =
            response422GetredditcryptotrendingGetRedditCryptoTrendingValue;
    }

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default, default);

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default, default);

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsJsonElement(JsonElement value) =>
        new(default, default, Optional<JsonElement>.Some(value), default, default, default);

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsResponse422GetredditcryptotrendingGetRedditCryptoTrending(Response422GetredditcryptotrendingGetRedditCryptoTrending value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<Response422GetredditcryptotrendingGetRedditCryptoTrending>.Some(value),
            default);

    private static GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetJsonElement(out JsonElement value) => _jsonElementValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetredditcryptotrendingGetRedditCryptoTrending([NotNullWhen(true)] out Response422GetredditcryptotrendingGetRedditCryptoTrending? value) =>
        _response422GetredditcryptotrendingGetRedditCryptoTrendingValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<JsonElement, TResult> onJsonElement,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetredditcryptotrendingGetRedditCryptoTrending, TResult> onResponse422GetredditcryptotrendingGetRedditCryptoTrending,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetJsonElement(out var jsonElementValue) => onJsonElement(jsonElementValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetredditcryptotrendingGetRedditCryptoTrending(
                out var response422GetredditcryptotrendingGetRedditCryptoTrendingValue) => onResponse422GetredditcryptotrendingGetRedditCryptoTrending(
                response422GetredditcryptotrendingGetRedditCryptoTrendingValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<JsonElement> onJsonElement,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetredditcryptotrendingGetRedditCryptoTrending> onResponse422GetredditcryptotrendingGetRedditCryptoTrending,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetJsonElement(out var jsonElementValue)) onJsonElement(jsonElementValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetredditcryptotrendingGetRedditCryptoTrending(
            out var response422GetredditcryptotrendingGetRedditCryptoTrendingValue)) onResponse422GetredditcryptotrendingGetRedditCryptoTrending(
            response422GetredditcryptotrendingGetRedditCryptoTrendingValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError)} holds no value.");
    }

    private static Task<GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            404 => response.Json<JsonElement>().As(AsJsonElement),
            422 => response.Json<Response422GetredditcryptotrendingGetRedditCryptoTrending>().As(
                AsResponse422GetredditcryptotrendingGetRedditCryptoTrending),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError> Response { get; } = new(
        Create);
}
