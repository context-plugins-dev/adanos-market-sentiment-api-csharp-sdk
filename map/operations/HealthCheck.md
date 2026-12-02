<!-- Generated file — do not edit; regenerated with the SDK. -->

# HealthCheck — operations

Accessor: `client.HealthCheck` · Source: `src/AdanosMarketSentimentApi/Api/HealthCheck.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/AdanosMarketSentimentApi/Models/HealthResponse.cs` |

### GetNewsHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetNewsHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `HealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `HealthResponse` | `src/AdanosMarketSentimentApi/Models/HealthResponse.cs` |

### GetPolymarketHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetPolymarketHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PolymarketHealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `PolymarketHealthResponse` | `src/AdanosMarketSentimentApi/Models/PolymarketHealthResponse.cs` |

### GetRedditCryptoHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetRedditCryptoHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CryptoHealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `CryptoHealthResponse` | `src/AdanosMarketSentimentApi/Models/CryptoHealthResponse.cs` |

### GetRootHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetRootHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RootHealthResponse`
- **Error**: `ApiException<GetRootHealthError>` — **Case A (typed)**
- **Error accessors**: `TryGetRootHealthResponse([NotNullWhen(true)] out RootHealthResponse? value)` [503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RootHealthResponse` | `src/AdanosMarketSentimentApi/Models/RootHealthResponse.cs` |
| `GetRootHealthError` | `src/AdanosMarketSentimentApi/Errors/GetRootHealthError.cs` |

### GetXHealth

- **Server group**: `DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi`
- **Signature**: `GetXHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `XHealthResponse`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `XHealthResponse` | `src/AdanosMarketSentimentApi/Models/XHealthResponse.cs` |

