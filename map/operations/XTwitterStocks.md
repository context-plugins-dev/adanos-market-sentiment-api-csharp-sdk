<!-- Generated file — do not edit; regenerated with the SDK. -->

# XTwitterStocks — operations

Accessor: `client.XTwitterStocks` · Source: `src/AdanosMarketSentimentApi/Api/XTwitterStocks.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompareXStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareXStocks(CompareXStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers`, `from` ← `From`, `to` ← `To`
- **Returns**: `XCompareResponse`
- **Error**: `ApiException<CompareXStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422ComparexstocksCompareXStocks([NotNullWhen(true)] out Response422ComparexstocksCompareXStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareXStocksRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/CompareXStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XCompareResponse` | `src/AdanosMarketSentimentApi/Models/XCompareResponse.cs` |
| `CompareXStocksError` | `src/AdanosMarketSentimentApi/Errors/CompareXStocksError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422ComparexstocksCompareXStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422ComparexstocksCompareXStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXMarketSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXMarketSentiment(GetXMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `XMarketSentimentResponse`
- **Error**: `ApiException<GetXMarketSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxmarketsentimentGetXMarketSentiment([NotNullWhen(true)] out Response422GetxmarketsentimentGetXMarketSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXMarketSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXMarketSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/XMarketSentimentResponse.cs` |
| `GetXMarketSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetXMarketSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxmarketsentimentGetXMarketSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxmarketsentimentGetXMarketSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXStats

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `XStatsResponse`
- **Error**: `ApiException<GetXStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `XStatsResponse` | `src/AdanosMarketSentimentApi/Models/XStatsResponse.cs` |
| `GetXStatsError` | `src/AdanosMarketSentimentApi/Errors/GetXStatsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXStockExplanation

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXStockExplanation(GetXStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `StockExplanationResponse`
- **Error**: `ApiException<GetXStockExplanationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxstockexplanationGetXStockExplanation([NotNullWhen(true)] out Response422GetxstockexplanationGetXStockExplanation? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetJsonElement(out JsonElement value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXStockExplanationRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockExplanationRequest.cs` |
| `StockExplanationResponse` | `src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs` |
| `GetXStockExplanationError` | `src/AdanosMarketSentimentApi/Errors/GetXStockExplanationError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxstockexplanationGetXStockExplanation` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxstockexplanationGetXStockExplanation.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXStockRawMentions

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXStockRawMentions(GetXStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `XRawMentionsResponse`
- **Error**: `ApiException<GetXStockRawMentionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxstockrawmentionsGetXStockRawMentions([NotNullWhen(true)] out Response422GetxstockrawmentionsGetXStockRawMentions? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXStockRawMentionsRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockRawMentionsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/XRawMentionsResponse.cs` |
| `GetXStockRawMentionsError` | `src/AdanosMarketSentimentApi/Errors/GetXStockRawMentionsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxstockrawmentionsGetXStockRawMentions` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxstockrawmentionsGetXStockRawMentions.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXStockSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXStockSentiment(GetXStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `XStockDetailResponse`
- **Error**: `ApiException<GetXStockSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422GetxstocksentimentGetXStockSentiment([NotNullWhen(true)] out Response422GetxstocksentimentGetXStockSentiment? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXStockSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XStockDetailResponse` | `src/AdanosMarketSentimentApi/Models/XStockDetailResponse.cs` |
| `GetXStockSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetXStockSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422GetxstocksentimentGetXStockSentiment` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxstocksentimentGetXStockSentiment.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXTrendingCountries

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXTrendingCountries(GetXTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<XTrendingCountry>`
- **Error**: `ApiException<GetXTrendingCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxtrendingcountriesGetXTrendingCountries([NotNullWhen(true)] out Response422GetxtrendingcountriesGetXTrendingCountries? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXTrendingCountriesRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingCountriesRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XTrendingCountry` | `src/AdanosMarketSentimentApi/Models/XTrendingCountry.cs` |
| `GetXTrendingCountriesError` | `src/AdanosMarketSentimentApi/Errors/GetXTrendingCountriesError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxtrendingcountriesGetXTrendingCountries` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxtrendingcountriesGetXTrendingCountries.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXTrendingSectors

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXTrendingSectors(GetXTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<XTrendingSector>`
- **Error**: `ApiException<GetXTrendingSectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxtrendingsectorsGetXTrendingSectors([NotNullWhen(true)] out Response422GetxtrendingsectorsGetXTrendingSectors? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXTrendingSectorsRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingSectorsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `XTrendingSector` | `src/AdanosMarketSentimentApi/Models/XTrendingSector.cs` |
| `GetXTrendingSectorsError` | `src/AdanosMarketSentimentApi/Errors/GetXTrendingSectorsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxtrendingsectorsGetXTrendingSectors` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxtrendingsectorsGetXTrendingSectors.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetXTrendingStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetXTrendingStocks(GetXTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `type` ← `Type`
- **Returns**: `IReadOnlyList<XTrendingStock>`
- **Error**: `ApiException<GetXTrendingStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422GetxtrendingstocksGetXTrendingStocks([NotNullWhen(true)] out Response422GetxtrendingstocksGetXTrendingStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetXTrendingStocksRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `TypeGetXTrendingStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/TypeGetXTrendingStocks.cs` |
| `XTrendingStock` | `src/AdanosMarketSentimentApi/Models/XTrendingStock.cs` |
| `GetXTrendingStocksError` | `src/AdanosMarketSentimentApi/Errors/GetXTrendingStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422GetxtrendingstocksGetXTrendingStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422GetxtrendingstocksGetXTrendingStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchXStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchXStocks(SearchXStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `XSearchResponse`
- **Error**: `ApiException<SearchXStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422SearchxstocksSearchXStocks([NotNullWhen(true)] out Response422SearchxstocksSearchXStocks? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchXStocksRequest` | `src/AdanosMarketSentimentApi/Requests/XTwitterStocks/SearchXStocksRequest.cs` |
| `XSearchResponse` | `src/AdanosMarketSentimentApi/Models/XSearchResponse.cs` |
| `SearchXStocksError` | `src/AdanosMarketSentimentApi/Errors/SearchXStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422SearchxstocksSearchXStocks` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422SearchxstocksSearchXStocks.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

