<!-- Generated file — do not edit; regenerated with the SDK. -->

# FinanceSentiment — operations

Accessor: `client.FinanceSentiment` · Source: `src/AdanosMarketSentimentApi/Api/FinanceSentiment.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AnalyzeSentimentText

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AnalyzeSentimentText(AnalyzeSentimentTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SentimentAnalyzeResponse`
- **Error**: `ApiException<AnalyzeSentimentTextError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetJsonElement(out JsonElement value)` [403, 503] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyzeSentimentTextRequest` | `src/AdanosMarketSentimentApi/Requests/FinanceSentiment/AnalyzeSentimentTextRequest.cs` |
| `SentimentAnalyzeRequest` | `src/AdanosMarketSentimentApi/Models/SentimentAnalyzeRequest.cs` |
| `SentimentAnalyzeResponse` | `src/AdanosMarketSentimentApi/Models/SentimentAnalyzeResponse.cs` |
| `AnalyzeSentimentTextError` | `src/AdanosMarketSentimentApi/Errors/AnalyzeSentimentTextError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HttpValidationError` | `src/AdanosMarketSentimentApi/Models/HttpValidationError.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### AnalyzeSentimentText1

- **Auth**: `options.ApiKeyAuth`
- **Signature**: `AnalyzeSentimentText1(AnalyzeSentimentText1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `SentimentAnalyzeResponse`
- **Error**: `ApiException<AnalyzeSentimentText1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401] · `TryGetJsonElement(out JsonElement value)` [403, 503] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyzeSentimentText1Request` | `src/AdanosMarketSentimentApi/Requests/FinanceSentiment/AnalyzeSentimentText1Request.cs` |
| `SentimentAnalyzeRequest` | `src/AdanosMarketSentimentApi/Models/SentimentAnalyzeRequest.cs` |
| `SentimentAnalyzeResponse` | `src/AdanosMarketSentimentApi/Models/SentimentAnalyzeResponse.cs` |
| `AnalyzeSentimentText1Error` | `src/AdanosMarketSentimentApi/Errors/AnalyzeSentimentText1Error.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HttpValidationError` | `src/AdanosMarketSentimentApi/Models/HttpValidationError.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

