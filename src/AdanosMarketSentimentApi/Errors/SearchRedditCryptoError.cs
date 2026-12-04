using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class SearchRedditCryptoError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422SearchredditcryptoSearchRedditCrypto> _response422SearchredditcryptoSearchRedditCryptoValue;

    private SearchRedditCryptoError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422SearchredditcryptoSearchRedditCrypto> response422SearchredditcryptoSearchRedditCryptoValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422SearchredditcryptoSearchRedditCryptoValue = response422SearchredditcryptoSearchRedditCryptoValue;
    }

    private static SearchRedditCryptoError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchRedditCryptoError AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchRedditCryptoError AsResponse422SearchredditcryptoSearchRedditCrypto(Response422SearchredditcryptoSearchRedditCrypto value) =>
        new(default, default, Optional<Response422SearchredditcryptoSearchRedditCrypto>.Some(value), default);

    private static SearchRedditCryptoError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422SearchredditcryptoSearchRedditCrypto([NotNullWhen(true)] out Response422SearchredditcryptoSearchRedditCrypto? value) =>
        _response422SearchredditcryptoSearchRedditCryptoValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422SearchredditcryptoSearchRedditCrypto, TResult> onResponse422SearchredditcryptoSearchRedditCrypto,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422SearchredditcryptoSearchRedditCrypto(
                out var response422SearchredditcryptoSearchRedditCryptoValue) => onResponse422SearchredditcryptoSearchRedditCrypto(
                response422SearchredditcryptoSearchRedditCryptoValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchRedditCryptoError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422SearchredditcryptoSearchRedditCrypto> onResponse422SearchredditcryptoSearchRedditCrypto,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422SearchredditcryptoSearchRedditCrypto(
            out var response422SearchredditcryptoSearchRedditCryptoValue)) onResponse422SearchredditcryptoSearchRedditCrypto(
            response422SearchredditcryptoSearchRedditCryptoValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchRedditCryptoError)} holds no value.");
    }

    private static Task<SearchRedditCryptoError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422SearchredditcryptoSearchRedditCrypto>().As(
                AsResponse422SearchredditcryptoSearchRedditCrypto),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchRedditCryptoError> Response { get; } = new(Create);
}
