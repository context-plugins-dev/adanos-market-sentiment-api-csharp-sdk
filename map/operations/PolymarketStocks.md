<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolymarketStocks — operations

Accessor: `client.PolymarketStocks` · Source: `src/AdanosMarketSentimentApi/Api/PolymarketStocks.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ComparePolymarketStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `ComparePolymarketStocks(ComparePolymarketStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers`, `from` ← `From`, `to` ← `To`
- **Returns**: `PolymarketCompareResponse`
- **Error**: `ApiException<ComparePolymarketStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Comparepolymarketstocks1([NotNullWhen(true)] out Response422Comparepolymarketstocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ComparePolymarketStocksRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/ComparePolymarketStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketCompareResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketCompareResponse.cs` |
| `ComparePolymarketStocksError` | `src/AdanosMarketSentimentApi/Errors/ComparePolymarketStocksError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Comparepolymarketstocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Comparepolymarketstocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketMarketSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketMarketSentiment(GetPolymarketMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `PolymarketMarketSentimentResponse`
- **Error**: `ApiException<GetPolymarketMarketSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getpolymarketmarketsentiment1([NotNullWhen(true)] out Response422Getpolymarketmarketsentiment1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketMarketSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketMarketSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketMarketSentimentResponse.cs` |
| `GetPolymarketMarketSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketMarketSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getpolymarketmarketsentiment1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarketmarketsentiment1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketStats

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PolymarketStatsResponse`
- **Error**: `ApiException<GetPolymarketStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PolymarketStatsResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketStatsResponse.cs` |
| `GetPolymarketStatsError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketStatsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketStock

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketStock(GetPolymarketStockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `PolymarketStockDetailResponse`
- **Error**: `ApiException<GetPolymarketStockError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422Getpolymarketstock1([NotNullWhen(true)] out Response422Getpolymarketstock1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketStockRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketStockRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketStockDetailResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketStockDetailResponse.cs` |
| `GetPolymarketStockError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketStockError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422Getpolymarketstock1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarketstock1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketStockRawMentions

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketStockRawMentions(GetPolymarketStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `PolymarketRawMentionsResponse`
- **Error**: `ApiException<GetPolymarketStockRawMentionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422Getpolymarketstockrawmentions1([NotNullWhen(true)] out Response422Getpolymarketstockrawmentions1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketStockRawMentionsRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketStockRawMentionsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketRawMentionsResponse.cs` |
| `GetPolymarketStockRawMentionsError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketStockRawMentionsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422Getpolymarketstockrawmentions1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarketstockrawmentions1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketTrendingCountries

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketTrendingCountries(GetPolymarketTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<PolymarketTrendingCountry>`
- **Error**: `ApiException<GetPolymarketTrendingCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getpolymarkettrendingcountries1([NotNullWhen(true)] out Response422Getpolymarkettrendingcountries1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketTrendingCountriesRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingCountriesRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketTrendingCountry` | `src/AdanosMarketSentimentApi/Models/PolymarketTrendingCountry.cs` |
| `GetPolymarketTrendingCountriesError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingCountriesError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getpolymarkettrendingcountries1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarkettrendingcountries1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketTrendingSectors

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketTrendingSectors(GetPolymarketTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<PolymarketTrendingSector>`
- **Error**: `ApiException<GetPolymarketTrendingSectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getpolymarkettrendingsectors1([NotNullWhen(true)] out Response422Getpolymarkettrendingsectors1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketTrendingSectorsRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingSectorsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `PolymarketTrendingSector` | `src/AdanosMarketSentimentApi/Models/PolymarketTrendingSector.cs` |
| `GetPolymarketTrendingSectorsError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingSectorsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getpolymarkettrendingsectors1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarkettrendingsectors1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetPolymarketTrendingStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetPolymarketTrendingStocks(GetPolymarketTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `type` ← `Type`
- **Returns**: `IReadOnlyList<PolymarketTrendingStock>`
- **Error**: `ApiException<GetPolymarketTrendingStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getpolymarkettrendingstocks1([NotNullWhen(true)] out Response422Getpolymarkettrendingstocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPolymarketTrendingStocksRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `Type11` | `src/AdanosMarketSentimentApi/Models/AnyOf/Type11.cs` |
| `PolymarketTrendingStock` | `src/AdanosMarketSentimentApi/Models/PolymarketTrendingStock.cs` |
| `GetPolymarketTrendingStocksError` | `src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getpolymarkettrendingstocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getpolymarkettrendingstocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchPolymarketStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchPolymarketStocks(SearchPolymarketStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `PolymarketSearchResponse`
- **Error**: `ApiException<SearchPolymarketStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422Searchpolymarketstocks1([NotNullWhen(true)] out Response422Searchpolymarketstocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchPolymarketStocksRequest` | `src/AdanosMarketSentimentApi/Requests/PolymarketStocks/SearchPolymarketStocksRequest.cs` |
| `PolymarketSearchResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketSearchResponse.cs` |
| `SearchPolymarketStocksError` | `src/AdanosMarketSentimentApi/Errors/SearchPolymarketStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422Searchpolymarketstocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Searchpolymarketstocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

