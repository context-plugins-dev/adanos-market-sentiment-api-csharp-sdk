<!-- Generated file — do not edit; regenerated with the SDK. -->

# NewsStocks — operations

Accessor: `client.NewsStocks` · Source: `src/AdanosMarketSentimentApi/Api/NewsStocks.cs` · 19 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompareNewsStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareNewsStocks(CompareNewsStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers`, `from` ← `From`, `to` ← `To`
- **Returns**: `NewsCompareResponse`
- **Error**: `ApiException<CompareNewsStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422ComparenewsstocksCompareNewsStocks([NotNullWhen(true)] out Response422ComparenewsstocksCompareNewsStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareNewsStocksRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/CompareNewsStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `NewsCompareResponse` | `src/AdanosMarketSentimentApi/Models/NewsCompareResponse.cs` |
| `CompareNewsStocksError` | `src/AdanosMarketSentimentApi/Errors/CompareNewsStocksError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422ComparenewsstocksCompareNewsStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422ComparenewsstocksCompareNewsStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers`, `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `NewsCompareResponse`
- **Error**: `ApiException<CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422ComparenewsstocksCompareNewsStocks([NotNullWhen(true)] out Response422ComparenewsstocksCompareNewsStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsCompareResponse` | `src/AdanosMarketSentimentApi/Models/NewsCompareResponse.cs` |
| `CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422ComparenewsstocksCompareNewsStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422ComparenewsstocksCompareNewsStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsMarketSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsMarketSentiment(GetNewsMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `NewsMarketSentimentResponse`
- **Error**: `ApiException<GetNewsMarketSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetnewsmarketsentimentGetNewsMarketSentiment([NotNullWhen(true)] out Response422GetnewsmarketsentimentGetNewsMarketSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsMarketSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsMarketSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `NewsMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/NewsMarketSentimentResponse.cs` |
| `GetNewsMarketSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetNewsMarketSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewsmarketsentimentGetNewsMarketSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsmarketsentimentGetNewsMarketSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `NewsMarketSentimentResponse`
- **Error**: `ApiException<GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetnewsmarketsentimentGetNewsMarketSentiment([NotNullWhen(true)] out Response422GetnewsmarketsentimentGetNewsMarketSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/NewsMarketSentimentResponse.cs` |
| `GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewsmarketsentimentGetNewsMarketSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsmarketsentimentGetNewsMarketSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStats

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `NewsStatsResponse`
- **Error**: `ApiException<GetNewsStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHttpValidationError([NotNullWhen(true)] out HttpValidationError? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NewsStatsResponse` | `src/AdanosMarketSentimentApi/Models/NewsStatsResponse.cs` |
| `GetNewsStatsError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStatsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HttpValidationError` | `src/AdanosMarketSentimentApi/Models/HttpValidationError.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockExplanation

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockExplanation(GetNewsStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `StockExplanationResponse`
- **Error**: `ApiException<GetNewsStockExplanationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetnewsstockexplanationGetNewsStockExplanation([NotNullWhen(true)] out Response422GetnewsstockexplanationGetNewsStockExplanation? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetJsonElement(out JsonElement value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockExplanationRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockExplanationRequest.cs` |
| `StockExplanationResponse` | `src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs` |
| `GetNewsStockExplanationError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockExplanationError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewsstockexplanationGetNewsStockExplanation` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstockexplanationGetNewsStockExplanation.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockExplanation1

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockExplanation1(GetNewsStockExplanation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `StockExplanationResponse`
- **Error**: `ApiException<GetNewsStockExplanation1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetnewsstockexplanationGetNewsStockExplanation([NotNullWhen(true)] out Response422GetnewsstockexplanationGetNewsStockExplanation? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetJsonElement(out JsonElement value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockExplanation1Request` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockExplanation1Request.cs` |
| `StockExplanationResponse` | `src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs` |
| `GetNewsStockExplanation1Error` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockExplanation1Error.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewsstockexplanationGetNewsStockExplanation` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstockexplanationGetNewsStockExplanation.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockMentions

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockMentions(GetNewsStockMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `NewsRawMentionsResponse`
- **Error**: `ApiException<GetNewsStockMentionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetnewsstockmentionsGetNewsStockMentions([NotNullWhen(true)] out Response422GetnewsstockmentionsGetNewsStockMentions? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockMentionsRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockMentionsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `NewsRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/NewsRawMentionsResponse.cs` |
| `GetNewsStockMentionsError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockMentionsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetnewsstockmentionsGetNewsStockMentions` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstockmentionsGetNewsStockMentions.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `NewsRawMentionsResponse`
- **Error**: `ApiException<GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetnewsstockmentionsGetNewsStockMentions([NotNullWhen(true)] out Response422GetnewsstockmentionsGetNewsStockMentions? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/NewsRawMentionsResponse.cs` |
| `GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewsstockmentionsGetNewsStockMentions` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstockmentionsGetNewsStockMentions.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockSentiment(GetNewsStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `NewsStockSentiment`
- **Error**: `ApiException<GetNewsStockSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetnewsstocksentimentGetNewsStockSentiment([NotNullWhen(true)] out Response422GetnewsstocksentimentGetNewsStockSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `NewsStockSentiment` | `src/AdanosMarketSentimentApi/Models/NewsStockSentiment.cs` |
| `GetNewsStockSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetnewsstocksentimentGetNewsStockSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstocksentimentGetNewsStockSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`
- **Returns**: `NewsStockSentiment`
- **Error**: `ApiException<GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetnewsstocksentimentGetNewsStockSentiment([NotNullWhen(true)] out Response422GetnewsstocksentimentGetNewsStockSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsStockSentiment` | `src/AdanosMarketSentimentApi/Models/NewsStockSentiment.cs` |
| `GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetnewsstocksentimentGetNewsStockSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewsstocksentimentGetNewsStockSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingCountries

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingCountries(GetNewsTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingCountry>`
- **Error**: `ApiException<GetNewsTrendingCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingcountriesGetNewsTrendingCountries([NotNullWhen(true)] out Response422GetnewstrendingcountriesGetNewsTrendingCountries? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingCountriesRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingCountriesRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `Source` | `src/AdanosMarketSentimentApi/Models/AnyOf/Source.cs` |
| `NewsTrendingCountry` | `src/AdanosMarketSentimentApi/Models/NewsTrendingCountry.cs` |
| `GetNewsTrendingCountriesError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingCountriesError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingcountriesGetNewsTrendingCountries` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingcountriesGetNewsTrendingCountries.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingCountry>`
- **Error**: `ApiException<GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingcountriesGetNewsTrendingCountries([NotNullWhen(true)] out Response422GetnewstrendingcountriesGetNewsTrendingCountries? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsTrendingCountry` | `src/AdanosMarketSentimentApi/Models/NewsTrendingCountry.cs` |
| `GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingcountriesGetNewsTrendingCountries` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingcountriesGetNewsTrendingCountries.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingSectors

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingSectors(GetNewsTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingSector>`
- **Error**: `ApiException<GetNewsTrendingSectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingsectorsGetNewsTrendingSectors([NotNullWhen(true)] out Response422GetnewstrendingsectorsGetNewsTrendingSectors? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingSectorsRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingSectorsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `Source` | `src/AdanosMarketSentimentApi/Models/AnyOf/Source.cs` |
| `NewsTrendingSector` | `src/AdanosMarketSentimentApi/Models/NewsTrendingSector.cs` |
| `GetNewsTrendingSectorsError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingSectorsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingsectorsGetNewsTrendingSectors` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingsectorsGetNewsTrendingSectors.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingSector>`
- **Error**: `ApiException<GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingsectorsGetNewsTrendingSectors([NotNullWhen(true)] out Response422GetnewstrendingsectorsGetNewsTrendingSectors? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `NewsTrendingSector` | `src/AdanosMarketSentimentApi/Models/NewsTrendingSector.cs` |
| `GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingsectorsGetNewsTrendingSectors` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingsectorsGetNewsTrendingSectors.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingStocks(GetNewsTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `type` ← `Type`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingStock>`
- **Error**: `ApiException<GetNewsTrendingStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingstocksGetNewsTrendingStocks([NotNullWhen(true)] out Response422GetnewstrendingstocksGetNewsTrendingStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingStocksRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `TypeGetNewsTrendingStocksAnyOf` | `src/AdanosMarketSentimentApi/Models/AnyOf/TypeGetNewsTrendingStocksAnyOf.cs` |
| `Source` | `src/AdanosMarketSentimentApi/Models/AnyOf/Source.cs` |
| `NewsTrendingStock` | `src/AdanosMarketSentimentApi/Models/NewsTrendingStock.cs` |
| `GetNewsTrendingStocksError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingstocksGetNewsTrendingStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingstocksGetNewsTrendingStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `days` ← `Days`, `limit` ← `Limit`, `offset` ← `Offset`, `type` ← `Type`, `source` ← `Source`
- **Returns**: `IReadOnlyList<NewsTrendingStock>`
- **Error**: `ApiException<GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422GetnewstrendingstocksGetNewsTrendingStocks([NotNullWhen(true)] out Response422GetnewstrendingstocksGetNewsTrendingStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs` |
| `TypeGetNewsTrendingStocks` | `src/AdanosMarketSentimentApi/Models/Enums/TypeGetNewsTrendingStocks.cs` |
| `NewsTrendingStock` | `src/AdanosMarketSentimentApi/Models/NewsTrendingStock.cs` |
| `GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError` | `src/AdanosMarketSentimentApi/Errors/GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetnewstrendingstocksGetNewsTrendingStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetnewstrendingstocksGetNewsTrendingStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchNewsStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchNewsStocks(SearchNewsStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `NewsSearchResponse`
- **Error**: `ApiException<SearchNewsStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422SearchnewsstocksSearchNewsStocks([NotNullWhen(true)] out Response422SearchnewsstocksSearchNewsStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchNewsStocksRequest` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/SearchNewsStocksRequest.cs` |
| `NewsSearchResponse` | `src/AdanosMarketSentimentApi/Models/NewsSearchResponse.cs` |
| `SearchNewsStocksError` | `src/AdanosMarketSentimentApi/Errors/SearchNewsStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422SearchnewsstocksSearchNewsStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422SearchnewsstocksSearchNewsStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchNewsStocks1

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchNewsStocks1(SearchNewsStocks1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `NewsSearchResponse`
- **Error**: `ApiException<SearchNewsStocks1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422SearchnewsstocksSearchNewsStocks([NotNullWhen(true)] out Response422SearchnewsstocksSearchNewsStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchNewsStocks1Request` | `src/AdanosMarketSentimentApi/Requests/NewsStocks/SearchNewsStocks1Request.cs` |
| `NewsSearchResponse` | `src/AdanosMarketSentimentApi/Models/NewsSearchResponse.cs` |
| `SearchNewsStocks1Error` | `src/AdanosMarketSentimentApi/Errors/SearchNewsStocks1Error.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422SearchnewsstocksSearchNewsStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422SearchnewsstocksSearchNewsStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

