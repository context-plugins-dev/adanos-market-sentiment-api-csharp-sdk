<!-- Generated file — do not edit; regenerated with the SDK. -->

# RedditStocks — operations

Accessor: `client.RedditStocks` · Source: `src/AdanosMarketSentimentApi/Api/RedditStocks.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompareStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `CompareStocks(CompareStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Tickers`
- **Query params (wire ← C#)**: `tickers` ← `Tickers`, `from` ← `From`, `to` ← `To`
- **Returns**: `CompareResponse`
- **Error**: `ApiException<CompareStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetCompareLimitError([NotNullWhen(true)] out CompareLimitError? value)` [400] · `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Comparestocks1([NotNullWhen(true)] out Response422Comparestocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompareStocksRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/CompareStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `CompareResponse` | `src/AdanosMarketSentimentApi/Models/CompareResponse.cs` |
| `CompareStocksError` | `src/AdanosMarketSentimentApi/Errors/CompareStocksError.cs` |
| `CompareLimitError` | `src/AdanosMarketSentimentApi/Models/CompareLimitError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Comparestocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Comparestocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetRedditMarketSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetRedditMarketSentiment(GetRedditMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `RedditMarketSentimentResponse`
- **Error**: `ApiException<GetRedditMarketSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getredditmarketsentiment1([NotNullWhen(true)] out Response422Getredditmarketsentiment1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRedditMarketSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetRedditMarketSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `RedditMarketSentimentResponse` | `src/AdanosMarketSentimentApi/Models/RedditMarketSentimentResponse.cs` |
| `GetRedditMarketSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetRedditMarketSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getredditmarketsentiment1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getredditmarketsentiment1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetStats

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RedditStatsResponse`
- **Error**: `ApiException<GetStatsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RedditStatsResponse` | `src/AdanosMarketSentimentApi/Models/RedditStatsResponse.cs` |
| `GetStatsError` | `src/AdanosMarketSentimentApi/Errors/GetStatsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetStockExplanation

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetStockExplanation(GetStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Returns**: `StockExplanationResponse`
- **Error**: `ApiException<GetStockExplanationError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getstockexplanation1([NotNullWhen(true)] out Response422Getstockexplanation1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetJsonElement(out JsonElement value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStockExplanationRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockExplanationRequest.cs` |
| `StockExplanationResponse` | `src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs` |
| `GetStockExplanationError` | `src/AdanosMarketSentimentApi/Errors/GetStockExplanationError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getstockexplanation1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getstockexplanation1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetStockRawMentions

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetStockRawMentions(GetStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `include_inherited` ← `IncludeInherited`
- **Returns**: `RedditRawMentionsResponse`
- **Error**: `ApiException<GetStockRawMentionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetResponse422Getstockrawmentions1([NotNullWhen(true)] out Response422Getstockrawmentions1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStockRawMentionsRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockRawMentionsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `RedditRawMentionsResponse` | `src/AdanosMarketSentimentApi/Models/RedditRawMentionsResponse.cs` |
| `GetStockRawMentionsError` | `src/AdanosMarketSentimentApi/Errors/GetStockRawMentionsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Getstockrawmentions1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getstockrawmentions1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetStockSentiment

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetStockSentiment(GetStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ticker`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`
- **Returns**: `StockSentiment`
- **Error**: `ApiException<GetStockSentimentError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetUnsupportedAssetError([NotNullWhen(true)] out UnsupportedAssetError? value)` [404] · `TryGetResponse422Getstocksentiment1([NotNullWhen(true)] out Response422Getstocksentiment1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStockSentimentRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockSentimentRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `StockSentiment` | `src/AdanosMarketSentimentApi/Models/StockSentiment.cs` |
| `GetStockSentimentError` | `src/AdanosMarketSentimentApi/Errors/GetStockSentimentError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `UnsupportedAssetError` | `src/AdanosMarketSentimentApi/Models/UnsupportedAssetError.cs` |
| `Response422Getstocksentiment1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Getstocksentiment1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetTrendingCountries

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetTrendingCountries(GetTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<TrendingCountry>`
- **Error**: `ApiException<GetTrendingCountriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422Gettrendingcountries1([NotNullWhen(true)] out Response422Gettrendingcountries1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrendingCountriesRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingCountriesRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `TrendingCountry` | `src/AdanosMarketSentimentApi/Models/TrendingCountry.cs` |
| `GetTrendingCountriesError` | `src/AdanosMarketSentimentApi/Errors/GetTrendingCountriesError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Gettrendingcountries1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Gettrendingcountries1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetTrendingSectors

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetTrendingSectors(GetTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`
- **Returns**: `IReadOnlyList<TrendingSector>`
- **Error**: `ApiException<GetTrendingSectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422Gettrendingsectors1([NotNullWhen(true)] out Response422Gettrendingsectors1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrendingSectorsRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingSectorsRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `TrendingSector` | `src/AdanosMarketSentimentApi/Models/TrendingSector.cs` |
| `GetTrendingSectorsError` | `src/AdanosMarketSentimentApi/Errors/GetTrendingSectorsError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Gettrendingsectors1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Gettrendingsectors1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### GetTrendingStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `GetTrendingStocks(GetTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `from` ← `From`, `to` ← `To`, `limit` ← `Limit`, `offset` ← `Offset`, `type` ← `Type`
- **Returns**: `IReadOnlyList<TrendingStock>`
- **Error**: `ApiException<GetTrendingStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetHistoricalLimitError([NotNullWhen(true)] out HistoricalLimitError? value)` [403] · `TryGetJsonElement(out JsonElement value)` [404] · `TryGetResponse422Gettrendingstocks1([NotNullWhen(true)] out Response422Gettrendingstocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrendingStocksRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingStocksRequest.cs` |
| `From` | `src/AdanosMarketSentimentApi/Models/AnyOf/From.cs` |
| `To` | `src/AdanosMarketSentimentApi/Models/AnyOf/To.cs` |
| `Type11` | `src/AdanosMarketSentimentApi/Models/AnyOf/Type11.cs` |
| `TrendingStock` | `src/AdanosMarketSentimentApi/Models/TrendingStock.cs` |
| `GetTrendingStocksError` | `src/AdanosMarketSentimentApi/Errors/GetTrendingStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `HistoricalLimitError` | `src/AdanosMarketSentimentApi/Models/HistoricalLimitError.cs` |
| `Response422Gettrendingstocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Gettrendingstocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

### SearchStocks

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Auth**: `options.ApiKeyAuth`
- **Signature**: `SearchStocks(SearchStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `limit` ← `Limit`
- **Returns**: `SearchResponse`
- **Error**: `ApiException<SearchStocksError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 503, 504] · `TryGetResponse422Searchstocks1([NotNullWhen(true)] out Response422Searchstocks1? value)` [422] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchStocksRequest` | `src/AdanosMarketSentimentApi/Requests/RedditStocks/SearchStocksRequest.cs` |
| `SearchResponse` | `src/AdanosMarketSentimentApi/Models/SearchResponse.cs` |
| `SearchStocksError` | `src/AdanosMarketSentimentApi/Errors/SearchStocksError.cs` |
| `ErrorResponseModel` | `src/AdanosMarketSentimentApi/Models/ErrorResponseModel.cs` |
| `Response422Searchstocks1` | `src/AdanosMarketSentimentApi/Models/AnyOf/Response422Searchstocks1.cs` |
| `RateLimitError` | `src/AdanosMarketSentimentApi/Models/RateLimitError.cs` |

