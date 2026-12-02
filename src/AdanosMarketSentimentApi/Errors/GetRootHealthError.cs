using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core.ErrorResponse;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Models;

namespace AdanosMarketSentimentApi.Errors;

public sealed class GetRootHealthError : ApiError
{
    private readonly Optional<RootHealthResponse> _rootHealthResponseValue;

    private GetRootHealthError(Optional<RootHealthResponse> rootHealthResponseValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _rootHealthResponseValue = rootHealthResponseValue;
    }

    private static GetRootHealthError AsRootHealthResponse(RootHealthResponse value) =>
        new(Optional<RootHealthResponse>.Some(value), default);

    private static GetRootHealthError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetRootHealthResponse([NotNullWhen(true)] out RootHealthResponse? value) =>
        _rootHealthResponseValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RootHealthResponse, TResult> onRootHealthResponse,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRootHealthResponse(out var rootHealthResponseValue) => onRootHealthResponse(
                rootHealthResponseValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetRootHealthError)} holds no value.")
        };

    public void Match(Action<RootHealthResponse> onRootHealthResponse, Action<RawError> otherwise)
    {
        if (TryGetRootHealthResponse(out var rootHealthResponseValue)) onRootHealthResponse(rootHealthResponseValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetRootHealthError)} holds no value.");
    }

    private static Task<GetRootHealthError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            503 => response.Json<RootHealthResponse>().As(AsRootHealthResponse),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetRootHealthError> Response { get; } = new(Create);
}
