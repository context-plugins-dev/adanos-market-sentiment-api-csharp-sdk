<!-- Generated file — do not edit; regenerated with the SDK. -->

# RedditCrypto — operations

Accessor: `client.RedditCrypto` · Source: `src/AdanosMarketSentimentApi/Api/RedditCrypto.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompareRedditCryptoTokens

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareRedditCryptoTokens(CompareRedditCryptoTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbols`
- **Query params (wire ← C#)**: `symbols` ← `Symbols`, `from` ← `From`, `to` ← `To`
- **Returns**: `CryptoCompareResponse`
- **Error**: `ApiException<CompareRedditCryptoTokensError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422CompareredditcryptotokensCompareRedditCryptoTokens([NotNullWhen(true)] out Response422CompareredditcryptotokensCompareRedditCryptoTokens? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareRedditCryptoTokensRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/CompareRedditCryptoTokensRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CryptoCompareResponse` | `src/AdanosMarketSentimentApi/Models/CryptoCompareResponse.cs` |
| `CompareRedditCryptoTokensError` | `src/AdanosMarketSentimentApi/Errors/CompareRedditCryptoTokensError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422CompareredditcryptotokensCompareRedditCryptoTokens` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422CompareredditcryptotokensCompareRedditCryptoTokens.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi(CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbols`
- **Query params (wire ← C#)**: `symbols` ← `Symbols`, `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `CryptoCompareResponse`
- **Error**: `ApiException<CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422CompareredditcryptotokensCompareRedditCryptoTokens([NotNullWhen(true)] out Response422CompareredditcryptotokensCompareRedditCryptoTokens? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs` |
| `CryptoCompareResponse` | `src/AdanosMarketSentimentApi/Models/CryptoCompareResponse.cs` |
| `CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError` | `src/AdanosMarketSentimentApi/Errors/CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422CompareredditcryptotokensCompareRedditCryptoTokens` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422CompareredditcryptotokensCompareRedditCryptoTokens.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoMarketSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoMarketSentiment(GetRedditCryptoMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `CryptoMarketSentimentResponse`
- **Error**: `ApiException<GetRedditCryptoMarketSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment([NotNullWhen(true)] out Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoMarketSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoMarketSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CryptoMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/CryptoMarketSentimentResponse.cs` |
| `GetRedditCryptoMarketSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoMarketSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `CryptoMarketSentimentResponse`
- **Error**: `ApiException<GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment([NotNullWhen(true)] out Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs` |
| `CryptoMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/CryptoMarketSentimentResponse.cs` |
| `GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptomarketsentimentGetRedditCryptoMarketSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoStats

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CryptoStatsResponse`
- **Error**: `ApiException<GetRedditCryptoStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CryptoStatsResponse` | `src/AdanosMarketSentimentApi/Models/CryptoStatsResponse.cs` |
| `GetRedditCryptoStatsError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoStatsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoToken

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoToken(GetRedditCryptoTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `CryptoTokenSentiment`
- **Error**: `ApiException<GetRedditCryptoTokenError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetredditcryptotokenGetRedditCryptoToken([NotNullWhen(true)] out Response422GetredditcryptotokenGetRedditCryptoToken? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTokenRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CryptoTokenSentiment` | `src/AdanosMarketSentimentApi/Models/CryptoTokenSentiment.cs` |
| `GetRedditCryptoTokenError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetredditcryptotokenGetRedditCryptoToken` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotokenGetRedditCryptoToken.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `CryptoTokenSentiment`
- **Error**: `ApiException<GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetredditcryptotokenGetRedditCryptoToken([NotNullWhen(true)] out Response422GetredditcryptotokenGetRedditCryptoToken? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs` |
| `CryptoTokenSentiment` | `src/AdanosMarketSentimentApi/Models/CryptoTokenSentiment.cs` |
| `GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetredditcryptotokenGetRedditCryptoToken` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotokenGetRedditCryptoToken.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoTokenMentions

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoTokenMentions(GetRedditCryptoTokenMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `include_inherited` ← `IncludeInherited`
- **Returns**: `CryptoRawMentionsResponse`
- **Error**: `ApiException<GetRedditCryptoTokenMentionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions([NotNullWhen(true)] out Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTokenMentionsRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenMentionsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CryptoRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/CryptoRawMentionsResponse.cs` |
| `GetRedditCryptoTokenMentionsError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenMentionsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Symbol`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`, `include_inherited` ← `IncludeInherited`
- **Returns**: `CryptoRawMentionsResponse`
- **Error**: `ApiException<GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions([NotNullWhen(true)] out Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs` |
| `CryptoRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/CryptoRawMentionsResponse.cs` |
| `GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotokenmentionsGetRedditCryptoTokenMentions.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoTrending

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoTrending(GetRedditCryptoTrendingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<CryptoTrendingToken>`
- **Error**: `ApiException<GetRedditCryptoTrendingError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetredditcryptotrendingGetRedditCryptoTrending([NotNullWhen(true)] out Response422GetredditcryptotrendingGetRedditCryptoTrending? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTrendingRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTrendingRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CryptoTrendingToken` | `src/AdanosMarketSentimentApi/Models/CryptoTrendingToken.cs` |
| `GetRedditCryptoTrendingError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTrendingError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptotrendingGetRedditCryptoTrending` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotrendingGetRedditCryptoTrending.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<CryptoTrendingToken>`
- **Error**: `ApiException<GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetredditcryptotrendingGetRedditCryptoTrending([NotNullWhen(true)] out Response422GetredditcryptotrendingGetRedditCryptoTrending? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs` |
| `CryptoTrendingToken` | `src/AdanosMarketSentimentApi/Models/CryptoTrendingToken.cs` |
| `GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError` | `src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetredditcryptotrendingGetRedditCryptoTrending` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetredditcryptotrendingGetRedditCryptoTrending.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchRedditCrypto

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchRedditCrypto(SearchRedditCryptoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `CryptoSearchResponse`
- **Error**: `ApiException<SearchRedditCryptoError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422SearchredditcryptoSearchRedditCrypto([NotNullWhen(true)] out Response422SearchredditcryptoSearchRedditCrypto? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRedditCryptoRequest` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/SearchRedditCryptoRequest.cs` |
| `CryptoSearchResponse` | `src/AdanosMarketSentimentApi/Models/CryptoSearchResponse.cs` |
| `SearchRedditCryptoError` | `src/AdanosMarketSentimentApi/Errors/SearchRedditCryptoError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422SearchredditcryptoSearchRedditCrypto` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422SearchredditcryptoSearchRedditCrypto.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchRedditCrypto1

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchRedditCrypto1(SearchRedditCrypto1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `CryptoSearchResponse`
- **Error**: `ApiException<SearchRedditCrypto1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422SearchredditcryptoSearchRedditCrypto([NotNullWhen(true)] out Response422SearchredditcryptoSearchRedditCrypto? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRedditCrypto1Request` | `src/AdanosMarketSentimentApi/Requests/RedditCrypto/SearchRedditCrypto1Request.cs` |
| `CryptoSearchResponse` | `src/AdanosMarketSentimentApi/Models/CryptoSearchResponse.cs` |
| `SearchRedditCrypto1Error` | `src/AdanosMarketSentimentApi/Errors/SearchRedditCrypto1Error.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422SearchredditcryptoSearchRedditCrypto` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422SearchredditcryptoSearchRedditCrypto.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

