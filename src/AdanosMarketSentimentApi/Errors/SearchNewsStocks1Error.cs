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

    private readonly Optional<Response422SearchnewsstocksSearchNewsStocks> _response422SearchnewsstocksSearchNewsStocksValue;

    private SearchNewsStocks1Error(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<Response422SearchnewsstocksSearchNewsStocks> response422SearchnewsstocksSearchNewsStocksValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
        _rateLimitErrorValue = rateLimitErrorValue;
        _response422SearchnewsstocksSearchNewsStocksValue = response422SearchnewsstocksSearchNewsStocksValue;
    }

    private static SearchNewsStocks1Error AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default, default, default);

    private static SearchNewsStocks1Error AsRateLimitError(RateLimitError value) =>
        new(default, Optional<RateLimitError>.Some(value), default, default);

    private static SearchNewsStocks1Error AsResponse422SearchnewsstocksSearchNewsStocks(Response422SearchnewsstocksSearchNewsStocks value) =>
        new(default, default, Optional<Response422SearchnewsstocksSearchNewsStocks>.Some(value), default);

    private static SearchNewsStocks1Error AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public bool TryGetResponse422SearchnewsstocksSearchNewsStocks([NotNullWhen(true)] out Response422SearchnewsstocksSearchNewsStocks? value) =>
        _response422SearchnewsstocksSearchNewsStocksValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<Response422SearchnewsstocksSearchNewsStocks, TResult> onResponse422SearchnewsstocksSearchNewsStocks,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetResponse422SearchnewsstocksSearchNewsStocks(
                out var response422SearchnewsstocksSearchNewsStocksValue) => onResponse422SearchnewsstocksSearchNewsStocks(
                response422SearchnewsstocksSearchNewsStocksValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchNewsStocks1Error)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel,
        Action<RateLimitError> onRateLimitError,
        Action<Response422SearchnewsstocksSearchNewsStocks> onResponse422SearchnewsstocksSearchNewsStocks,
        Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetResponse422SearchnewsstocksSearchNewsStocks(
            out var response422SearchnewsstocksSearchNewsStocksValue)) onResponse422SearchnewsstocksSearchNewsStocks(
            response422SearchnewsstocksSearchNewsStocksValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchNewsStocks1Error)} holds no value.");
    }

    private static Task<SearchNewsStocks1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 503 or 504 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            422 => response.Json<Response422SearchnewsstocksSearchNewsStocks>().As(
                AsResponse422SearchnewsstocksSearchNewsStocks),
            429 => response.Json<RateLimitError>().As(AsRateLimitError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchNewsStocks1Error> Response { get; } = new(Create);
}
