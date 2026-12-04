using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<HistoricalLimitError> _historicalLimitErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions> _response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue;

    private GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<HistoricalLimitError> historicalLimitErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions> response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _historicalLimitErrorValue = historicalLimitErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue =
            response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue;
    }

    private static GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default, default);

    private static GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsHistoricalLimitError(HistoricalLimitError value) =>
        new(default, Optional<HistoricalLimitError>.Some(value), default, default, default);

    private static GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsRateLimitError(RateLimitError value) =>
        new(default, default, Optional<RateLimitError>.Some(value), default, default);

    private static GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions(Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions value) =>
        new(
            default,
            default,
            default,
            Optional<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions>.Some(value),
            default);

    private static GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value) =>
        _historicalLimitErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions([NotNullWhen(true)] out Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions? value) =>
        _response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<HistoricalLimitError, TResult> onHistoricalLimitError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions, TResult> onResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetHistoricalLimitError(out var historicalLimitErrorValue) => onHistoricalLimitError(
                historicalLimitErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions(
                out var response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue) => onResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions(
                response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<HistoricalLimitError> onHistoricalLimitError,
        Action<RateLimitError> onRateLimitError,
        Action<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions> onResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetHistoricalLimitError(out var historicalLimitErrorValue)) onHistoricalLimitError(
            historicalLimitErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions(
            out var response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue)) onResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions(
            response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentionsValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError)} holds no value.");
    }

    private static Task<GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            403 => response.Json<HistoricalLimitError>().As(AsHistoricalLimitError),
            422 => response.Json<Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions>().As(
                AsResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError> Response { get; } = new(
        Create);
}
