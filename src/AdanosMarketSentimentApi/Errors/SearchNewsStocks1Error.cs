using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Models.AnyOf;

namespace AdanosMarketSentimentApi.Errors;

public sealed class SearchNewsStocks1Error : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private readonly Optional<Response422Searchnewsstocks1> _response422Searchnewsstocks1Value;

    private SearchNewsStocks1Error(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422Searchnewsstocks1> response422Searchnewsstocks1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422Searchnewsstocks1Value = response422Searchnewsstocks1Value;
    }

    private static SearchNewsStocks1Error AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchNewsStocks1Error AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchNewsStocks1Error AsResponse422Searchnewsstocks1(Response422Searchnewsstocks1 value) =>
        new(default, default, Optional<Response422Searchnewsstocks1>.Some(value), default);

    private static SearchNewsStocks1Error AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422Searchnewsstocks1([NotNullWhen(true)] out Response422Searchnewsstocks1? value) =>
        _response422Searchnewsstocks1Value.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422Searchnewsstocks1, TResult> onResponse422Searchnewsstocks1,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422Searchnewsstocks1(
                out var response422Searchnewsstocks1Value) => onResponse422Searchnewsstocks1(
                response422Searchnewsstocks1Value),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchNewsStocks1Error)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422Searchnewsstocks1> onResponse422Searchnewsstocks1,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422Searchnewsstocks1(
            out var response422Searchnewsstocks1Value)) onResponse422Searchnewsstocks1(
            response422Searchnewsstocks1Value);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchNewsStocks1Error)} holds no value.");
    }

    private static Task<SearchNewsStocks1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422Searchnewsstocks1>().As(AsResponse422Searchnewsstocks1),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchNewsStocks1Error> Response { get; } = new(Create);
}
