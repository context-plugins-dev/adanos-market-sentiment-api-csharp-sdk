# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AdanosMarketSentimentApiClient](src/AdanosMarketSentimentApi/AdanosMarketSentimentApiClient.cs)

## FinanceSentiment

> Source: [FinanceSentiment](src/AdanosMarketSentimentApi/Api/FinanceSentiment.cs)

<details>
<summary><code>Task&lt;SentimentAnalyzeResponse&gt; AnalyzeSentimentText(AnalyzeSentimentTextRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Professional account required.** Free and Hobby accounts cannot use this endpoint.

Analyze a single financial or trading text using the Adanos finance-tuned sentiment engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FinanceSentiment.AnalyzeSentimentText(new AnalyzeSentimentTextRequest
    {
        Body = new SentimentAnalyzeRequest { Text = "TSLA looks like a short squeeze setup, loading calls" },
    });
    // TODO: Handle 'response' of type SentimentAnalyzeResponse
}
catch (ApiException<AnalyzeSentimentTextError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyzeSentimentTextRequest](src/AdanosMarketSentimentApi/Requests/FinanceSentiment/AnalyzeSentimentTextRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SentimentAnalyzeResponse](src/AdanosMarketSentimentApi/Models/SentimentAnalyzeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[AnalyzeSentimentTextError](src/AdanosMarketSentimentApi/Errors/AnalyzeSentimentTextError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SentimentAnalyzeResponse&gt; AnalyzeSentimentText1(AnalyzeSentimentText1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

**Professional account required.** Free and Hobby accounts cannot use this endpoint.

Returns the sentiment of one financial text, such as a news headline or a sentence about a company. Pass `target` (for example `Apple` or `AAPL`) to get the sentiment for that company. Scored by Adanos News Sentiment 5.5, our own model built for financial news.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.FinanceSentiment.AnalyzeSentimentText1(new AnalyzeSentimentText1Request
    {
        Body = new SentimentAnalyzeRequest { Text = "Apple beats earnings estimates and raises its dividend" },
    });
    // TODO: Handle 'response' of type SentimentAnalyzeResponse
}
catch (ApiException<AnalyzeSentimentText1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyzeSentimentText1Request](src/AdanosMarketSentimentApi/Requests/FinanceSentiment/AnalyzeSentimentText1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SentimentAnalyzeResponse](src/AdanosMarketSentimentApi/Models/SentimentAnalyzeResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[AnalyzeSentimentText1Error](src/AdanosMarketSentimentApi/Errors/AnalyzeSentimentText1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HealthCheck

> Source: [HealthCheck](src/AdanosMarketSentimentApi/Api/HealthCheck.cs)

<details>
<summary><code>Task&lt;HealthResponse&gt; GetHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shows whether Reddit Stocks data collection is running and when it last ran. No API key needed.

`scheduler.last_scrape` is the time of the most recent collection. For data, use `/trending`, `/stock/{ticker}` or `/search`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetHealth();
    // TODO: Handle 'response' of type HealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthResponse](src/AdanosMarketSentimentApi/Models/HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AdanosMarketSentimentApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;HealthResponse&gt; GetNewsHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shows whether News data collection is running and when it last ran. No API key needed.

`scheduler.last_scrape` is the time of the most recent collection. For data, use `/trending`, `/stock/{ticker}` or `/search`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetNewsHealth();
    // TODO: Handle 'response' of type HealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[HealthResponse](src/AdanosMarketSentimentApi/Models/HealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AdanosMarketSentimentApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketHealthResponse&gt; GetPolymarketHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shows whether Polymarket data collection is running and when it last ran. No API key needed.

`scheduler.last_scrape` is the time of the most recent collection. For data, use `/trending`, `/stock/{ticker}` or `/search`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetPolymarketHealth();
    // TODO: Handle 'response' of type PolymarketHealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketHealthResponse](src/AdanosMarketSentimentApi/Models/PolymarketHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AdanosMarketSentimentApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoHealthResponse&gt; GetRedditCryptoHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shows whether Reddit Crypto data collection is running and when it last ran. No API key needed.

`scheduler.last_scrape` is the time of the most recent collection. For data, use `/trending`, `/token/{symbol}` or `/search`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetRedditCryptoHealth();
    // TODO: Handle 'response' of type CryptoHealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoHealthResponse](src/AdanosMarketSentimentApi/Models/CryptoHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AdanosMarketSentimentApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RootHealthResponse&gt; GetRootHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Checks the database and data collection for every platform in one call.

No API key needed. This check is slower than the per-platform `/health`
endpoints, so poll those for routine monitoring.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetRootHealth();
    // TODO: Handle 'response' of type RootHealthResponse
}
catch (ApiException<GetRootHealthError> ex)
{
    if (ex.Error.TryGetRootHealthResponse(out var error))
    {
        // TODO: Handle 'error' of type RootHealthResponse
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RootHealthResponse](src/AdanosMarketSentimentApi/Models/RootHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRootHealthError](src/AdanosMarketSentimentApi/Errors/GetRootHealthError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XHealthResponse&gt; GetXHealth(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Shows whether X/Twitter data collection is running and when it last ran. No API key needed.

`scheduler.last_scrape` is the time of the most recent collection. For data, use `/trending`, `/stock/{ticker}` or `/search`.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HealthCheck.GetXHealth();
    // TODO: Handle 'response' of type XHealthResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XHealthResponse](src/AdanosMarketSentimentApi/Models/XHealthResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AdanosMarketSentimentApi/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## NewsStocks

> Source: [NewsStocks](src/AdanosMarketSentimentApi/Api/NewsStocks.cs)

<details>
<summary><code>Task&lt;NewsCompareResponse&gt; CompareNewsStocks(CompareNewsStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 companies side by side using news coverage.

Use it for watchlists: one compact row per ticker.
Results are sorted by `buzz_score` descending and include `trend`, `trend_history`, `source_count`, `sentiment_score`, `bullish_pct` and `bearish_pct`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).
Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use `/search` to check support.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.CompareNewsStocks(new CompareNewsStocksRequest
    {
        Tickers = "some example string",
    });
    // TODO: Handle 'response' of type NewsCompareResponse
}
catch (ApiException<CompareNewsStocksError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareNewsStocksRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/CompareNewsStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsCompareResponse](src/AdanosMarketSentimentApi/Models/NewsCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareNewsStocksError](src/AdanosMarketSentimentApi/Errors/CompareNewsStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsCompareResponse&gt; CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare multiple stock tickers side by side using the news sentiment dataset and buzz model.

Use it when you already know the tickers and want a compact ranked table instead of full detail reports.
Results are sorted by `buzz_score` descending and include `trend`, `trend_history`, `source_count`, `sentiment_score`, `bullish_pct` and `bearish_pct`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest
        {
            Tickers = "some example string",
        });
    // TODO: Handle 'response' of type NewsCompareResponse
}
catch (ApiException<CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsCompareResponse](src/AdanosMarketSentimentApi/Models/NewsCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/CompareNewsStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsMarketSentimentResponse&gt; GetNewsMarketSentiment(GetNewsMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one reading for all stock news coverage: overall buzz, sentiment split, activity trend, breadth and the `drivers` behind it, ranked by `buzz_score`.

Here `buzz_score` compares overall stock news flow with its own trailing 90-day baseline:
- around `50` = normal news activity
- higher = broader coverage than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsMarketSentiment(new GetNewsMarketSentimentRequest());
    // TODO: Handle 'response' of type NewsMarketSentimentResponse
}
catch (ApiException<GetNewsMarketSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsMarketSentimentRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsMarketSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/NewsMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsMarketSentimentError](src/AdanosMarketSentimentApi/Errors/GetNewsMarketSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsMarketSentimentResponse&gt; GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the service-level News market sentiment snapshot across all tracked stocks when you want a single News-wide market state instead of per-ticker rankings.
It includes service-wide buzz, sentiment split, activity trend, breadth metrics and the top drivers by current `buzz_score`.

`buzz_score` here means relative News market heat, not pure bullishness.
It measures how hot overall stock news flow is versus News' own trailing 90-day baseline:
- around `50` = normal news activity
- higher = broader coverage than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest());
    // TODO: Handle 'response' of type NewsMarketSentimentResponse
}
catch (ApiException<GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/NewsMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsMarketSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsStatsResponse&gt; GetNewsStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns high-level coverage statistics for the news stocks dataset.

Includes:
- total mention rows stored
- distinct tickers with news data
- today's UTC mention and distinct ticker counts
- total supported tickers in the reference universe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStats();
    // TODO: Handle 'response' of type NewsStatsResponse
}
catch (ApiException<GetNewsStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsStatsResponse](src/AdanosMarketSentimentApi/Models/NewsStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStatsError](src/AdanosMarketSentimentApi/Errors/GetNewsStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StockExplanationResponse&gt; GetNewsStockExplanation(GetNewsStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an AI-generated explanation for why a stock is trending in the news dataset, anchored to article evidence.

**Includes:**
- `explanation`: 1-2 sentence summary of why the stock is trending
- `cached`: whether this was served from cache
- `generated_at`: when the explanation was generated
- `model`: the language model that wrote the explanation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockExplanation(new GetNewsStockExplanationRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type StockExplanationResponse
}
catch (ApiException<GetNewsStockExplanationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockExplanationRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockExplanationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StockExplanationResponse](src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockExplanationError](src/AdanosMarketSentimentApi/Errors/GetNewsStockExplanationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StockExplanationResponse&gt; GetNewsStockExplanation1(GetNewsStockExplanation1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an AI-generated explanation for why a stock is trending in the news dataset, anchored to article evidence.

**Includes:**
- `explanation`: 1-2 sentence summary of why the stock is trending
- `cached`: whether this was served from cache
- `generated_at`: when the explanation was generated
- `model`: which LLM model generated the explanation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockExplanation1(new GetNewsStockExplanation1Request
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type StockExplanationResponse
}
catch (ApiException<GetNewsStockExplanation1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockExplanation1Request](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockExplanation1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StockExplanationResponse](src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockExplanation1Error](src/AdanosMarketSentimentApi/Errors/GetNewsStockExplanation1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsRawMentionsResponse&gt; GetNewsStockMentions(GetNewsStockMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw news mention rows for a specific stock ticker within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- article-level snippets
- original timestamps
- source attribution for raw rows

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- supported tickers with no rows return `200` with `results=[]`
- unsupported tickers return `404`, regardless of the requested window or offset

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockMentions(new GetNewsStockMentionsRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type NewsRawMentionsResponse
}
catch (ApiException<GetNewsStockMentionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockMentionsRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockMentionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsRawMentionsResponse](src/AdanosMarketSentimentApi/Models/NewsRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockMentionsError](src/AdanosMarketSentimentApi/Errors/GetNewsStockMentionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsRawMentionsResponse&gt; GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw news mention rows for a specific stock ticker within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- article-level snippets
- original timestamps
- source attribution for raw rows

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- empty result sets return `200` with `results=[]`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest
        {
            Ticker = "some example string",
        });
    // TODO: Handle 'response' of type NewsRawMentionsResponse
}
catch (ApiException<GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsRawMentionsResponse](src/AdanosMarketSentimentApi/Models/NewsRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsStockMentionsAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsStockSentiment&gt; GetNewsStockSentiment(GetNewsStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the news report for one stock ticker.

**Includes:**
- `buzz_score`: normalized news activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `source_count`: coverage volume and source breadth signals
- `daily_trend`: daily news activity and sentiment values
- `top_mentions`: representative recent articles from the selected period, with source attribution
- `top_sources`: top source contributors by mention count

Returns `200` with `found: false` when the ticker is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
ticker is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockSentiment(new GetNewsStockSentimentRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type NewsStockSentiment
}
catch (ApiException<GetNewsStockSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockSentimentRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsStockSentiment](src/AdanosMarketSentimentApi/Models/NewsStockSentiment.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockSentimentError](src/AdanosMarketSentimentApi/Errors/GetNewsStockSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsStockSentiment&gt; GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Return the detailed news sentiment report for one stock ticker.

**Includes:**
- `buzz_score`: normalized news activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `source_count`: coverage volume and source breadth signals
- `daily_trend`: daily news activity and sentiment values
- `top_mentions`: representative recent articles from the selected period, with source attribution
- `top_sources`: top source contributors by mention count

Returns `200` with `found: false` when the ticker is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
ticker is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest
        {
            Ticker = "some example string",
        });
    // TODO: Handle 'response' of type NewsStockSentiment
}
catch (ApiException<GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsStockSentiment](src/AdanosMarketSentimentApi/Models/NewsStockSentiment.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsStockSentimentAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingCountry&gt;&gt; GetNewsTrendingCountries(GetNewsTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the countries with the strongest aggregated news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `source_count`: coverage volume and breadth signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the country result

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingCountries(new GetNewsTrendingCountriesRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingCountry>
}
catch (ApiException<GetNewsTrendingCountriesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingCountriesRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingCountry](src/AdanosMarketSentimentApi/Models/NewsTrendingCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingCountriesError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingCountriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingCountry&gt;&gt; GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the countries with the strongest aggregated news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `source_count`: coverage volume and breadth signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the country result

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingCountry>
}
catch (ApiException<GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingCountry](src/AdanosMarketSentimentApi/Models/NewsTrendingCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingCountriesAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingSector&gt;&gt; GetNewsTrendingSectors(GetNewsTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the sectors with the strongest aggregated news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `source_count`: coverage volume and breadth signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the sector result

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingSectors(new GetNewsTrendingSectorsRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingSector>
}
catch (ApiException<GetNewsTrendingSectorsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingSectorsRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingSectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingSector](src/AdanosMarketSentimentApi/Models/NewsTrendingSector.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingSectorsError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingSectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingSector&gt;&gt; GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the sectors with the strongest aggregated news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `source_count`: coverage volume and breadth signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the sector result

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingSector>
}
catch (ApiException<GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingSector](src/AdanosMarketSentimentApi/Models/NewsTrendingSector.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingSectorsAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingStock&gt;&gt; GetNewsTrendingStocks(GetNewsTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stocks with the strongest news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `source_count`: coverage volume and source breadth signals
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingStocks(new GetNewsTrendingStocksRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingStock>
}
catch (ApiException<GetNewsTrendingStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingStocksRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingStock](src/AdanosMarketSentimentApi/Models/NewsTrendingStock.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingStocksError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;NewsTrendingStock&gt;&gt; GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stocks with the strongest news coverage activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions/articles and source breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `source_count`: coverage volume and source breadth signals
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

Use `source` only when you want the ranking filtered to one publisher or source family.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApi(
        new GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest());
    // TODO: Handle 'response' of type IReadOnlyList<NewsTrendingStock>
}
catch (ApiException<GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[NewsTrendingStock](src/AdanosMarketSentimentApi/Models/NewsTrendingStock.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError](src/AdanosMarketSentimentApi/Errors/GetNewsTrendingStocksAdanosMarketSentimentApiDocumentationNewsStocksApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsSearchResponse&gt; SearchNewsStocks(SearchNewsStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search stocks by ticker, company name or alias in the News universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact `summary` block for the last 7 UTC calendar days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.SearchNewsStocks(new SearchNewsStocksRequest
    {
        Q = "some example string",
        Limit = 20,
    });
    // TODO: Handle 'response' of type NewsSearchResponse
}
catch (ApiException<SearchNewsStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchNewsStocksRequest](src/AdanosMarketSentimentApi/Requests/NewsStocks/SearchNewsStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsSearchResponse](src/AdanosMarketSentimentApi/Models/NewsSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchNewsStocksError](src/AdanosMarketSentimentApi/Errors/SearchNewsStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;NewsSearchResponse&gt; SearchNewsStocks1(SearchNewsStocks1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search stocks by ticker, company name or alias in the News universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact `summary` block for the last 7 UTC calendar days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.NewsStocks.SearchNewsStocks1(new SearchNewsStocks1Request
    {
        Q = "some example string",
        Limit = 20,
    });
    // TODO: Handle 'response' of type NewsSearchResponse
}
catch (ApiException<SearchNewsStocks1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchNewsStocks1Request](src/AdanosMarketSentimentApi/Requests/NewsStocks/SearchNewsStocks1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[NewsSearchResponse](src/AdanosMarketSentimentApi/Models/NewsSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchNewsStocks1Error](src/AdanosMarketSentimentApi/Errors/SearchNewsStocks1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PolymarketStocks

> Source: [PolymarketStocks](src/AdanosMarketSentimentApi/Api/PolymarketStocks.cs)

<details>
<summary><code>Task&lt;PolymarketCompareResponse&gt; ComparePolymarketStocks(ComparePolymarketStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 stock or ETF tickers side by side using Polymarket market activity.

Use it for watchlists: one compact row per ticker.
Results are sorted by `buzz_score` descending and include `trend`, `trend_history`, `trade_count`, `market_count`, `current_market_count`, `unique_traders`, `sentiment_score`, `bullish_pct`, `bearish_pct` and `total_liquidity`.
`trend` is flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).
Each requested ticker gets one row. Tickers are Instrument Graph keys, as on `/stock/{ticker}`; keys used before the Graph switch are not rewritten. Keys without activity in the period, including keys that are not Graph keys, return zeroed metrics. Keys that are not Graph keys have no company name; use `/search` to find a key.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.ComparePolymarketStocks(new ComparePolymarketStocksRequest
    {
        Tickers = "TSLA,NVDA,SKHY",
    });
    // TODO: Handle 'response' of type PolymarketCompareResponse
}
catch (ApiException<ComparePolymarketStocksError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ComparePolymarketStocksRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/ComparePolymarketStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketCompareResponse](src/AdanosMarketSentimentApi/Models/PolymarketCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[ComparePolymarketStocksError](src/AdanosMarketSentimentApi/Errors/ComparePolymarketStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketMarketSentimentResponse&gt; GetPolymarketMarketSentiment(GetPolymarketMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one reading for all stock-related Polymarket activity: overall buzz, sentiment split, activity trend, breadth and the `drivers` behind it, ranked by `buzz_score`.

Here `buzz_score` compares overall Polymarket stock-market activity with its own trailing 90-day baseline:
- around `50` = normal market activity
- higher = more active than usual
- lower = quieter than usual

`trend` is flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketMarketSentiment(
        new GetPolymarketMarketSentimentRequest());
    // TODO: Handle 'response' of type PolymarketMarketSentimentResponse
}
catch (ApiException<GetPolymarketMarketSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketMarketSentimentRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketMarketSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/PolymarketMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketMarketSentimentError](src/AdanosMarketSentimentApi/Errors/GetPolymarketMarketSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketStatsResponse&gt; GetPolymarketStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns high-level database coverage metrics for the Polymarket stock dataset.

Use this endpoint to understand how much market activity is indexed:
- total aggregated trade activity
- total distinct markets captured
- unique stock tickers with indexed Polymarket market rows
- currently open markets and tickers
- today's UTC trade activity, traded markets and traded tickers
- supported ticker count from the reference universe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketStats();
    // TODO: Handle 'response' of type PolymarketStatsResponse
}
catch (ApiException<GetPolymarketStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketStatsResponse](src/AdanosMarketSentimentApi/Models/PolymarketStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketStatsError](src/AdanosMarketSentimentApi/Errors/GetPolymarketStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketStockDetailResponse&gt; GetPolymarketStock(GetPolymarketStockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns Polymarket-based sentiment and activity for one stock ticker.

The response combines:
- Period metrics for the date window defined by `from`/`to`.
- Representative market-level evidence in `top_mentions`.
- A compact current market read in `pulse`.

**Fields:**
- `sentiment_score`, `bullish_pct`, `bearish_pct`: outcome-aware sentiment derived from Polymarket market prices and outcomes
- `buzz_score`: normalized activity score for the selected period; both bullish and bearish activity can increase buzz
- `trend`: recent flow momentum, comparing the current 3 UTC days with the previous 3 UTC days using trades, volume, market breadth and liquidity; this is not stock price movement
- `trade_count`, `market_count`, `unique_traders`, `total_liquidity`: period activity, breadth, observed participation and liquidity
- `daily_trend`: daily activity and sentiment values for the selected window
- `top_mentions`: representative Polymarket markets behind the ticker-level signals, including market-level `sentiment_score` and `buzz_score`
- `pulse`: compact current interpretation from the latest stored open-market snapshots

**Notes:**
- `pulse` describes the current state and does not repeat the aggregate fields. Use `top_mentions` for concrete market examples.
- `top_mentions` includes only markets observed active/open in the selected period; ranking prioritizes outcome-aware directional evidence, keeps opposing signals visible when present, then uses trade count, market status, volume and liquidity as tie-breakers.
- Prices, volume and liquidity in `top_mentions` come from the selected in-period snapshot, not necessarily the latest live market state.
- `active` indicates whether the market is currently open, so older in-period evidence can now be inactive, resolved or expired.
- `market_status` can be `tradable`, `open`, `resolved`, `expired` or `inactive`.
- For windows longer than snapshot retention, aggregate metrics still come from daily aggregates, while `top_mentions` is limited to retained market snapshots.
- `ticker` is an Instrument Graph key: a stock's company key (`SKHY` for SK hynix, `BNY`), an ETF's product key (`EWG`). Use `/search` to find a key by name or listing symbol.
- Returns `200` with `found: false` when the key is a Graph key but this service has no qualifying data in the requested window. Returns `404` when the key is not a Graph key, including keys used before the Graph switch (for example `BK`, `DAX`); there is no fallback or redirect. Returns `503` when the key lookup is unavailable.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketStock(new GetPolymarketStockRequest { Ticker = "AAPL" });
    // TODO: Handle 'response' of type PolymarketStockDetailResponse
}
catch (ApiException<GetPolymarketStockError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketStockRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketStockRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketStockDetailResponse](src/AdanosMarketSentimentApi/Models/PolymarketStockDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketStockError](src/AdanosMarketSentimentApi/Errors/GetPolymarketStockError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketRawMentionsResponse&gt; GetPolymarketStockRawMentions(GetPolymarketStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw Polymarket market snapshot rows for a specific ticker within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- original market questions, prices, liquidity, volume, trade counters and timestamps
- outcome-aware market price sentiment for individual snapshot rows
- repeated snapshots for the same market over time

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- Graph keys with no rows return `200` with `results=[]`
- keys that are not Graph keys return `404`, regardless of the requested window or offset; `503` when the key lookup is unavailable
- The same `condition_id` can appear multiple times across different `fetched_at` snapshots
- `active` indicates whether the market is currently open, using the latest stored state for that `condition_id`; `market_status` compactly distinguishes `tradable`, `open`, `resolved`, `expired` and `inactive`
- `buy_trades` and `sell_trades` are activity counters, not bullish/bearish sentiment

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketStockRawMentions(new GetPolymarketStockRawMentionsRequest
    {
        Ticker = "TSLA",
        Limit = 50,
        Offset = 0,
    });
    // TODO: Handle 'response' of type PolymarketRawMentionsResponse
}
catch (ApiException<GetPolymarketStockRawMentionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketStockRawMentionsRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketStockRawMentionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketRawMentionsResponse](src/AdanosMarketSentimentApi/Models/PolymarketRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketStockRawMentionsError](src/AdanosMarketSentimentApi/Errors/GetPolymarketStockRawMentionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PolymarketTrendingCountry&gt;&gt; GetPolymarketTrendingCountries(GetPolymarketTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the countries with the strongest aggregated Polymarket prediction-market activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `trade_count`, `market_count`, `unique_traders`, `total_liquidity`: activity, breadth, observed participation and liquidity signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: outcome-aware market sentiment signals
- `top_tickers`: up to 5 tickers driving the country result

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketTrendingCountries(
        new GetPolymarketTrendingCountriesRequest { Limit = 20, Offset = 0 });
    // TODO: Handle 'response' of type IReadOnlyList<PolymarketTrendingCountry>
}
catch (ApiException<GetPolymarketTrendingCountriesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketTrendingCountriesRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PolymarketTrendingCountry](src/AdanosMarketSentimentApi/Models/PolymarketTrendingCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketTrendingCountriesError](src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingCountriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PolymarketTrendingSector&gt;&gt; GetPolymarketTrendingSectors(GetPolymarketTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the sectors with the strongest aggregated Polymarket prediction-market activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `trade_count`, `market_count`, `unique_traders`, `total_liquidity`: activity, breadth, observed participation and liquidity signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: outcome-aware market sentiment signals
- `top_tickers`: up to 5 tickers driving the sector result

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketTrendingSectors(new GetPolymarketTrendingSectorsRequest
    {
        Limit = 20,
        Offset = 0,
    });
    // TODO: Handle 'response' of type IReadOnlyList<PolymarketTrendingSector>
}
catch (ApiException<GetPolymarketTrendingSectorsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketTrendingSectorsRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingSectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PolymarketTrendingSector](src/AdanosMarketSentimentApi/Models/PolymarketTrendingSector.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketTrendingSectorsError](src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingSectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;PolymarketTrendingStock&gt;&gt; GetPolymarketTrendingStocks(GetPolymarketTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stocks with the strongest Polymarket prediction-market activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking; bullish and bearish market activity can both rank highly
- `trend`: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: outcome-aware market sentiment signals
- `trade_count`, `market_count`, `unique_traders`, `total_liquidity`: activity, breadth, observed participation and liquidity signals
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values. For a closed single-day window with an available final Daily score, the final value equals `buzz_score`; live and multi-day values can differ. Missing days are `0.0`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.GetPolymarketTrendingStocks(new GetPolymarketTrendingStocksRequest
    {
        Limit = 20,
        Offset = 0,
        Type = TypeEnum.Stock,
    });
    // TODO: Handle 'response' of type IReadOnlyList<PolymarketTrendingStock>
}
catch (ApiException<GetPolymarketTrendingStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPolymarketTrendingStocksRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/GetPolymarketTrendingStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[PolymarketTrendingStock](src/AdanosMarketSentimentApi/Models/PolymarketTrendingStock.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetPolymarketTrendingStocksError](src/AdanosMarketSentimentApi/Errors/GetPolymarketTrendingStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PolymarketSearchResponse&gt; SearchPolymarketStocks(SearchPolymarketStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search the Instrument Graph's stocks and ETFs by key, company name, alias or listing symbol, then enrich the matches with Polymarket activity. `ticker` is the Graph key every Polymarket endpoint accepts (a stock's company key, an ETF's product key); a listing symbol such as `HXSCL` finds its company here but is not accepted by other endpoints. Results prioritize exact key matches first, then prefixes, then name/alias matches, with Polymarket trade counts breaking ties, and include a compact `summary` block for the last 7 UTC calendar days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.PolymarketStocks.SearchPolymarketStocks(new SearchPolymarketStocksRequest
    {
        Q = "tesla",
        Limit = 20,
    });
    // TODO: Handle 'response' of type PolymarketSearchResponse
}
catch (ApiException<SearchPolymarketStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchPolymarketStocksRequest](src/AdanosMarketSentimentApi/Requests/PolymarketStocks/SearchPolymarketStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PolymarketSearchResponse](src/AdanosMarketSentimentApi/Models/PolymarketSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchPolymarketStocksError](src/AdanosMarketSentimentApi/Errors/SearchPolymarketStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RedditCrypto

> Source: [RedditCrypto](src/AdanosMarketSentimentApi/Api/RedditCrypto.cs)

<details>
<summary><code>Task&lt;CryptoCompareResponse&gt; CompareRedditCryptoTokens(CompareRedditCryptoTokensRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 crypto symbols side by side over the same UTC calendar-day period.

Use it for watchlists: one compact row per symbol.
Results are sorted by `buzz_score` descending and include attributed `mentions`, `trend`, `trend_history`, `unique_posts`, `subreddit_count`, `sentiment_score`, `bullish_pct`, `bearish_pct` and `total_upvotes`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).
Each requested symbol gets one row. Symbols without activity in the period, including unsupported ones, return zeroed metrics. Unsupported symbols have no name; use `/search` to check support.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.CompareRedditCryptoTokens(new CompareRedditCryptoTokensRequest
    {
        Symbols = "some example string",
    });
    // TODO: Handle 'response' of type CryptoCompareResponse
}
catch (ApiException<CompareRedditCryptoTokensError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareRedditCryptoTokensRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/CompareRedditCryptoTokensRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoCompareResponse](src/AdanosMarketSentimentApi/Models/CryptoCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareRedditCryptoTokensError](src/AdanosMarketSentimentApi/Errors/CompareRedditCryptoTokensError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoCompareResponse&gt; CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi(CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 crypto symbols side by side over the same UTC calendar-day period.

Use it when you already know the symbols and want a compact ranked table instead of full detail reports.
Results are sorted by `buzz_score` descending and include attributed `mentions`, `trend`, `trend_history`, `unique_posts`, `subreddit_count`, `sentiment_score`, `bullish_pct`, `bearish_pct` and `total_upvotes`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApi(
        new CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
        {
            Symbols = "some example string",
        });
    // TODO: Handle 'response' of type CryptoCompareResponse
}
catch (ApiException<CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoCompareResponse](src/AdanosMarketSentimentApi/Models/CryptoCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError](src/AdanosMarketSentimentApi/Errors/CompareRedditCryptoTokensAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoMarketSentimentResponse&gt; GetRedditCryptoMarketSentiment(GetRedditCryptoMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one reading for all Reddit crypto discussion: overall buzz, sentiment split, activity trend, breadth and the `drivers` behind it, ranked by `buzz_score`.

Here `buzz_score` compares overall Reddit crypto discussion with its own trailing 90-day baseline:
- around `50` = normal Reddit crypto activity
- higher = more active than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

`mentions` includes inherited thread-context mentions. Use raw `/mentions` without
`include_inherited` for explicit-only rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoMarketSentiment(
        new GetRedditCryptoMarketSentimentRequest());
    // TODO: Handle 'response' of type CryptoMarketSentimentResponse
}
catch (ApiException<GetRedditCryptoMarketSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoMarketSentimentRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoMarketSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/CryptoMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoMarketSentimentError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoMarketSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoMarketSentimentResponse&gt; GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the service-level Reddit Crypto market sentiment snapshot across all tracked assets when you want a single Reddit-Crypto-wide market state instead of per-asset rankings.
It includes service-wide buzz, sentiment split, activity trend, breadth metrics and the top drivers by current `buzz_score`.

`buzz_score` here means relative Reddit Crypto market heat, not pure bullishness.
It measures how hot overall Reddit crypto discussion is versus Reddit Crypto's own trailing 90-day baseline:
- around `50` = normal Reddit crypto activity
- higher = more active than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

`mentions` includes inherited thread-context mentions. Use raw `/mentions` without
`include_inherited` for explicit-only rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApi(
        new GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest());
    // TODO: Handle 'response' of type CryptoMarketSentimentResponse
}
catch (ApiException<GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/CryptoMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoMarketSentimentAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoStatsResponse&gt; GetRedditCryptoStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns high-level Reddit Crypto dataset coverage metrics.

Includes:
- total mention rows stored
- number of distinct tracked symbols with data, exposed as `unique_tokens`
- today's UTC mention and distinct symbol counts, exposed as `unique_tokens_today`
- number of supported symbols, exposed as `supported_tokens`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoStats();
    // TODO: Handle 'response' of type CryptoStatsResponse
}
catch (ApiException<GetRedditCryptoStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoStatsResponse](src/AdanosMarketSentimentApi/Models/CryptoStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoStatsError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoTokenSentiment&gt; GetRedditCryptoToken(GetRedditCryptoTokenRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Reddit report for one crypto symbol.

**Includes:**
- `buzz_score`: normalized Reddit activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `daily_trend`: daily Reddit activity and sentiment values
- `top_mentions`: representative high-engagement Reddit posts or comments from the selected period

Returns `200` with `found: false` when the symbol is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
symbol is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoToken(new GetRedditCryptoTokenRequest
    {
        Symbol = "some example string",
    });
    // TODO: Handle 'response' of type CryptoTokenSentiment
}
catch (ApiException<GetRedditCryptoTokenError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTokenRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoTokenSentiment](src/AdanosMarketSentimentApi/Models/CryptoTokenSentiment.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTokenError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoRawMentionsResponse&gt; GetRedditCryptoTokenMentions(GetRedditCryptoTokenMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw Reddit mention rows for a specific crypto symbol within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- post/comment-level snippets
- original timestamps
- inherited-context filtering

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- `include_inherited=false` by default
- empty result sets return `200` with `results=[]`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoTokenMentions(new GetRedditCryptoTokenMentionsRequest
    {
        Symbol = "some example string",
    });
    // TODO: Handle 'response' of type CryptoRawMentionsResponse
}
catch (ApiException<GetRedditCryptoTokenMentionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTokenMentionsRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenMentionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoRawMentionsResponse](src/AdanosMarketSentimentApi/Models/CryptoRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTokenMentionsError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenMentionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoRawMentionsResponse&gt; GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw Reddit mention rows for a specific crypto symbol within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- post/comment-level snippets
- original timestamps
- inherited-context filtering

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- `include_inherited=false` by default
- empty result sets return `200` with `results=[]`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApi(
        new GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
        {
            Symbol = "some example string",
        });
    // TODO: Handle 'response' of type CryptoRawMentionsResponse
}
catch (ApiException<GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoRawMentionsResponse](src/AdanosMarketSentimentApi/Models/CryptoRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenMentionsAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoTokenSentiment&gt; GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed Reddit report for one crypto symbol.

**Includes:**
- `buzz_score`: normalized Reddit activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `daily_trend`: daily Reddit activity and sentiment values
- `top_mentions`: representative high-engagement Reddit posts or comments from the selected period

Returns `200` with `found: false` when the symbol is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
symbol is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApi(
        new GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest
        {
            Symbol = "some example string",
        });
    // TODO: Handle 'response' of type CryptoTokenSentiment
}
catch (ApiException<GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoTokenSentiment](src/AdanosMarketSentimentApi/Models/CryptoTokenSentiment.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTokenAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CryptoTrendingToken&gt;&gt; GetRedditCryptoTrending(GetRedditCryptoTrendingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the crypto assets with the strongest Reddit discussion activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoTrending(new GetRedditCryptoTrendingRequest());
    // TODO: Handle 'response' of type IReadOnlyList<CryptoTrendingToken>
}
catch (ApiException<GetRedditCryptoTrendingError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTrendingRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTrendingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CryptoTrendingToken](src/AdanosMarketSentimentApi/Models/CryptoTrendingToken.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTrendingError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTrendingError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;CryptoTrendingToken&gt;&gt; GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi(GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the crypto assets with the strongest Reddit discussion activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApi(
        new GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest());
    // TODO: Handle 'response' of type IReadOnlyList<CryptoTrendingToken>
}
catch (ApiException<GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[CryptoTrendingToken](src/AdanosMarketSentimentApi/Models/CryptoTrendingToken.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError](src/AdanosMarketSentimentApi/Errors/GetRedditCryptoTrendingAdanosMarketSentimentApiDocumentationRedditCryptoApiError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoSearchResponse&gt; SearchRedditCrypto(SearchRedditCryptoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search known crypto assets by symbol, name or alias. Results prioritize exact symbol matches first, then prefixes, then name/alias matches and include a compact `summary` block for the last 7 UTC calendar days.
Summary `mentions` includes inherited thread-context mentions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.SearchRedditCrypto(new SearchRedditCryptoRequest
    {
        Q = "some example string",
        Limit = 20,
    });
    // TODO: Handle 'response' of type CryptoSearchResponse
}
catch (ApiException<SearchRedditCryptoError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRedditCryptoRequest](src/AdanosMarketSentimentApi/Requests/RedditCrypto/SearchRedditCryptoRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoSearchResponse](src/AdanosMarketSentimentApi/Models/CryptoSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchRedditCryptoError](src/AdanosMarketSentimentApi/Errors/SearchRedditCryptoError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CryptoSearchResponse&gt; SearchRedditCrypto1(SearchRedditCrypto1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search known crypto assets by symbol, name or alias. Results prioritize exact symbol matches first, then prefixes, then name/alias matches and include a compact `summary` block for the last 7 UTC calendar days.
Summary `mentions` includes inherited thread-context mentions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditCrypto.SearchRedditCrypto1(new SearchRedditCrypto1Request
    {
        Q = "some example string",
        Limit = 20,
    });
    // TODO: Handle 'response' of type CryptoSearchResponse
}
catch (ApiException<SearchRedditCrypto1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRedditCrypto1Request](src/AdanosMarketSentimentApi/Requests/RedditCrypto/SearchRedditCrypto1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CryptoSearchResponse](src/AdanosMarketSentimentApi/Models/CryptoSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchRedditCrypto1Error](src/AdanosMarketSentimentApi/Errors/SearchRedditCrypto1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## RedditStocks

> Source: [RedditStocks](src/AdanosMarketSentimentApi/Api/RedditStocks.cs)

<details>
<summary><code>Task&lt;CompareResponse&gt; CompareStocks(CompareStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 stock or ETF tickers side by side over the same UTC calendar-day period.

Results are sorted by `buzz_score` descending and return the same core analytics used by
`/trending`: `buzz_score`, `trend`, `trend_history`, `mentions`, `unique_posts`,
`subreddit_count`, `sentiment_score`, `bullish_pct`, `bearish_pct` and `total_upvotes`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use `/search` to check support.

`mentions` includes inherited thread-context mentions. Use raw `/mentions` without
`include_inherited` for explicit-only rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.CompareStocks(new CompareStocksRequest { Tickers = "TSLA,NVDA,AMD" });
    // TODO: Handle 'response' of type CompareResponse
}
catch (ApiException<CompareStocksError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareStocksRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/CompareStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CompareResponse](src/AdanosMarketSentimentApi/Models/CompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareStocksError](src/AdanosMarketSentimentApi/Errors/CompareStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RedditMarketSentimentResponse&gt; GetRedditMarketSentiment(GetRedditMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one reading for all Reddit stock discussion: overall buzz, sentiment split, activity trend, breadth and the `drivers` behind it, ranked by `buzz_score`.

Here `buzz_score` compares overall Reddit stock activity with its own trailing 90-day baseline:
- around `50` = normal Reddit market activity
- higher = more active than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

`mentions` includes inherited thread-context mentions. Use raw `/mentions` without
`include_inherited` for explicit-only rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetRedditMarketSentiment(new GetRedditMarketSentimentRequest());
    // TODO: Handle 'response' of type RedditMarketSentimentResponse
}
catch (ApiException<GetRedditMarketSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRedditMarketSentimentRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetRedditMarketSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RedditMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/RedditMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetRedditMarketSentimentError](src/AdanosMarketSentimentApi/Errors/GetRedditMarketSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RedditStatsResponse&gt; GetStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns high-level Reddit stock dataset coverage metrics for questions like:
- how many stock mention rows are stored
- how many distinct tickers currently have Reddit data
- how many mention rows and distinct tickers are present today (UTC)
- how many supported tickers exist in the reference universe

Today's counters start at 00:00 UTC and include post, comment and inherited
thread-context mentions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetStats();
    // TODO: Handle 'response' of type RedditStatsResponse
}
catch (ApiException<GetStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RedditStatsResponse](src/AdanosMarketSentimentApi/Models/RedditStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetStatsError](src/AdanosMarketSentimentApi/Errors/GetStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StockExplanationResponse&gt; GetStockExplanation(GetStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an AI-generated explanation for why a stock is trending on Reddit, based on recent mention data and sentiment. Explanations are cached for 6 hours.

**Includes:**
- `explanation`: 1-2 sentence summary of why the stock is trending
- `cached`: whether this was served from cache
- `generated_at`: when the explanation was generated
- `model`: the language model that wrote the explanation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetStockExplanation(new GetStockExplanationRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type StockExplanationResponse
}
catch (ApiException<GetStockExplanationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStockExplanationRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockExplanationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StockExplanationResponse](src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetStockExplanationError](src/AdanosMarketSentimentApi/Errors/GetStockExplanationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RedditRawMentionsResponse&gt; GetStockRawMentions(GetStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw mention rows for a specific stock ticker within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- post/comment-level snippets
- original timestamps
- inherited-context filtering

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- `include_inherited=false` by default
- empty result sets return `200` with `results=[]`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetStockRawMentions(new GetStockRawMentionsRequest
    {
        Ticker = "some example string",
        Limit = 50,
        Offset = 0,
    });
    // TODO: Handle 'response' of type RedditRawMentionsResponse
}
catch (ApiException<GetStockRawMentionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStockRawMentionsRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockRawMentionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RedditRawMentionsResponse](src/AdanosMarketSentimentApi/Models/RedditRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetStockRawMentionsError](src/AdanosMarketSentimentApi/Errors/GetStockRawMentionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StockSentiment&gt; GetStockSentiment(GetStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Reddit report for one stock ticker.

**Includes:**
- `buzz_score`: normalized Reddit activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`, `positive_count`, `negative_count`, `neutral_count`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `daily_trend`: daily Reddit activity and sentiment values
- `top_mentions`: top explicit Reddit mentions from the selected period, ranked by upvotes
- `top_subreddits`: top subreddit contributors by attributed mention count

Use raw `/mentions` without `include_inherited` for explicit-only rows.

Returns `200` with `found: false` when the ticker is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
ticker is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetStockSentiment(new GetStockSentimentRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type StockSentiment
}
catch (ApiException<GetStockSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStockSentimentRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetStockSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StockSentiment](src/AdanosMarketSentimentApi/Models/StockSentiment.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetStockSentimentError](src/AdanosMarketSentimentApi/Errors/GetStockSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TrendingCountry&gt;&gt; GetTrendingCountries(GetTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the countries with the strongest aggregated Reddit stock discussion in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the country result
- `trend_history`: independent daily country buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period `buzz_score`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetTrendingCountries(new GetTrendingCountriesRequest
    {
        Limit = 10,
        Offset = 0,
    });
    // TODO: Handle 'response' of type IReadOnlyList<TrendingCountry>
}
catch (ApiException<GetTrendingCountriesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrendingCountriesRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TrendingCountry](src/AdanosMarketSentimentApi/Models/TrendingCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetTrendingCountriesError](src/AdanosMarketSentimentApi/Errors/GetTrendingCountriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TrendingSector&gt;&gt; GetTrendingSectors(GetTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the sectors with the strongest aggregated Reddit stock discussion in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the sector result
- `trend_history`: independent daily sector buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period `buzz_score`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetTrendingSectors(new GetTrendingSectorsRequest
    {
        Limit = 10,
        Offset = 0,
    });
    // TODO: Handle 'response' of type IReadOnlyList<TrendingSector>
}
catch (ApiException<GetTrendingSectorsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrendingSectorsRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingSectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TrendingSector](src/AdanosMarketSentimentApi/Models/TrendingSector.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetTrendingSectorsError](src/AdanosMarketSentimentApi/Errors/GetTrendingSectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;TrendingStock&gt;&gt; GetTrendingStocks(GetTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the Reddit stocks with the strongest discussion activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, upvotes and subreddit breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_posts`, `subreddit_count`, `total_upvotes`: attributed volume and engagement signals, including inherited thread-context mentions
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.GetTrendingStocks(new GetTrendingStocksRequest
    {
        Limit = 10,
        Offset = 0,
        Type = TypeEnum.Stock,
    });
    // TODO: Handle 'response' of type IReadOnlyList<TrendingStock>
}
catch (ApiException<GetTrendingStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTrendingStocksRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/GetTrendingStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[TrendingStock](src/AdanosMarketSentimentApi/Models/TrendingStock.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetTrendingStocksError](src/AdanosMarketSentimentApi/Errors/GetTrendingStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchResponse&gt; SearchStocks(SearchStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search stocks by ticker, company name or alias. Results prioritize match relevance first (exact ticker matches, then prefixes, then name/alias matches) and include a compact summary block for the last 7 UTC calendar days. Summary mentions include inherited thread-context mentions; use raw /mentions without include_inherited for explicit-only rows.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.RedditStocks.SearchStocks(new SearchStocksRequest { Q = "tesla", Limit = 20 });
    // TODO: Handle 'response' of type SearchResponse
}
catch (ApiException<SearchStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchStocksRequest](src/AdanosMarketSentimentApi/Requests/RedditStocks/SearchStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchResponse](src/AdanosMarketSentimentApi/Models/SearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchStocksError](src/AdanosMarketSentimentApi/Errors/SearchStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## XTwitterStocks

> Source: [XTwitterStocks](src/AdanosMarketSentimentApi/Api/XTwitterStocks.cs)

<details>
<summary><code>Task&lt;XCompareResponse&gt; CompareXStocks(CompareXStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Compare up to 10 stocks side by side using X/Twitter metrics over the same UTC calendar-day period.

Use it for watchlists: one compact row per ticker.
Results are sorted by `buzz_score` descending and include `trend`, `trend_history`, `mentions`, `unique_tweets`, `sentiment_score`, `bullish_pct`, `bearish_pct` and `total_upvotes`.
`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).
Each requested ticker gets one row. Tickers without activity in the period, including unsupported ones, return zeroed metrics. Unsupported tickers have no company name; use `/search` to check support.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.CompareXStocks(new CompareXStocksRequest { Tickers = "TSLA,NVDA,AMD" });
    // TODO: Handle 'response' of type XCompareResponse
}
catch (ApiException<CompareXStocksError> ex)
{
    if (ex.Error.TryGetCompareLimitError(out var error))
    {
        // TODO: Handle 'error' of type CompareLimitError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompareXStocksRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/CompareXStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XCompareResponse](src/AdanosMarketSentimentApi/Models/XCompareResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[CompareXStocksError](src/AdanosMarketSentimentApi/Errors/CompareXStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XMarketSentimentResponse&gt; GetXMarketSentiment(GetXMarketSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns one reading for all X/Twitter stock discussion: overall buzz, sentiment split, activity trend, breadth and the `drivers` behind it, ranked by `buzz_score`.

Here `buzz_score` compares overall X stock discussion with its own trailing 90-day baseline:
- around `50` = normal X market activity
- higher = more active than usual
- lower = quieter than usual

`trend` is activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today).

Use `sentiment_score`, `bullish_pct` and `bearish_pct` for direction.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXMarketSentiment(new GetXMarketSentimentRequest());
    // TODO: Handle 'response' of type XMarketSentimentResponse
}
catch (ApiException<GetXMarketSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXMarketSentimentRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXMarketSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XMarketSentimentResponse](src/AdanosMarketSentimentApi/Models/XMarketSentimentResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXMarketSentimentError](src/AdanosMarketSentimentApi/Errors/GetXMarketSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XStatsResponse&gt; GetXStats(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns high-level coverage and freshness metrics for the X/Twitter dataset.

Includes:
- total X mentions in the database
- number of unique tickers with X mentions
- today's UTC X mention and distinct ticker counts
- supported ticker count from the reference universe

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXStats();
    // TODO: Handle 'response' of type XStatsResponse
}
catch (ApiException<GetXStatsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XStatsResponse](src/AdanosMarketSentimentApi/Models/XStatsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXStatsError](src/AdanosMarketSentimentApi/Errors/GetXStatsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StockExplanationResponse&gt; GetXStockExplanation(GetXStockExplanationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns an AI-generated explanation for why a stock is trending on X/Twitter, anchored to tweet evidence with other platforms used only as cross-check context.

**Includes:**
- `explanation`: 1-2 sentence summary of why the stock is trending
- `cached`: whether this was served from cache
- `generated_at`: when the explanation was generated
- `model`: the language model that wrote the explanation

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXStockExplanation(new GetXStockExplanationRequest
    {
        Ticker = "some example string",
    });
    // TODO: Handle 'response' of type StockExplanationResponse
}
catch (ApiException<GetXStockExplanationError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXStockExplanationRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockExplanationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StockExplanationResponse](src/AdanosMarketSentimentApi/Models/StockExplanationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXStockExplanationError](src/AdanosMarketSentimentApi/Errors/GetXStockExplanationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XRawMentionsResponse&gt; GetXStockRawMentions(GetXStockRawMentionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns raw tweet rows for a specific ticker within the live raw-data retention window.
**Professional account required.** Free and Hobby accounts cannot use this endpoint.

**Use this endpoint when you need:**
- tweet-level snippets
- original timestamps
- engagement counters on the raw rows

**Notes:**
- Use `from` and `to` for explicit UTC date windows
- Results are ordered newest first and support deterministic `offset` + `limit` pagination
- empty result sets return `200` with `results=[]`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXStockRawMentions(new GetXStockRawMentionsRequest
    {
        Ticker = "TSLA",
        Limit = 50,
        Offset = 0,
    });
    // TODO: Handle 'response' of type XRawMentionsResponse
}
catch (ApiException<GetXStockRawMentionsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXStockRawMentionsRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockRawMentionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XRawMentionsResponse](src/AdanosMarketSentimentApi/Models/XRawMentionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXStockRawMentionsError](src/AdanosMarketSentimentApi/Errors/GetXStockRawMentionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XStockDetailResponse&gt; GetXStockSentiment(GetXStockSentimentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the X/Twitter report for one stock ticker.

**Includes:**
- `buzz_score`: normalized X/Twitter activity score for the selected period
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_tweets`, `total_upvotes`: volume and engagement signals
- `daily_trend`: daily X/Twitter activity and sentiment values
- `top_tweets`: representative high-engagement tweets from the selected period

Returns `200` with `found: false` when the ticker is supported but this service
has no qualifying data in the requested window. Returns `404` only when the
ticker is unsupported.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXStockSentiment(new GetXStockSentimentRequest { Ticker = "TSLA" });
    // TODO: Handle 'response' of type XStockDetailResponse
}
catch (ApiException<GetXStockSentimentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXStockSentimentRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXStockSentimentRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XStockDetailResponse](src/AdanosMarketSentimentApi/Models/XStockDetailResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXStockSentimentError](src/AdanosMarketSentimentApi/Errors/GetXStockSentimentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;XTrendingCountry&gt;&gt; GetXTrendingCountries(GetXTrendingCountriesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the countries with the strongest aggregated X/Twitter stock discussion in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `total_upvotes`: volume and engagement signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the country result
- `trend_history`: independent daily country buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period `buzz_score`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXTrendingCountries(new GetXTrendingCountriesRequest
    {
        Limit = 10,
        Offset = 0,
    });
    // TODO: Handle 'response' of type IReadOnlyList<XTrendingCountry>
}
catch (ApiException<GetXTrendingCountriesError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXTrendingCountriesRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingCountriesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[XTrendingCountry](src/AdanosMarketSentimentApi/Models/XTrendingCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXTrendingCountriesError](src/AdanosMarketSentimentApi/Errors/GetXTrendingCountriesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;XTrendingSector&gt;&gt; GetXTrendingSectors(GetXTrendingSectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the sectors with the strongest aggregated X/Twitter stock discussion in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `mentions`, `unique_tickers`, `total_upvotes`: volume and engagement signals
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `top_tickers`: up to 5 tickers driving the sector result
- `trend_history`: independent daily sector buzz scores, oldest to newest; length is max(requested days, 7); the live final value describes today so far and can differ from period `buzz_score`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXTrendingSectors(new GetXTrendingSectorsRequest
    {
        Limit = 10,
        Offset = 0,
    });
    // TODO: Handle 'response' of type IReadOnlyList<XTrendingSector>
}
catch (ApiException<GetXTrendingSectorsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXTrendingSectorsRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingSectorsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[XTrendingSector](src/AdanosMarketSentimentApi/Models/XTrendingSector.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXTrendingSectorsError](src/AdanosMarketSentimentApi/Errors/GetXTrendingSectorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;XTrendingStock&gt;&gt; GetXTrendingStocks(GetXTrendingStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the stocks with the strongest X/Twitter discussion activity in the selected period, ranked by `buzz_score`.

**Includes:**
- `buzz_score`: normalized 0-100 activity score used for ranking
- `trend`: activity momentum over the current 3 UTC days vs previous 3 UTC days using mentions, likes and author breadth; not price movement. For `from`/`to`, anchors at `to` (or now when `to` is today)
- `sentiment_score`, `bullish_pct`, `bearish_pct`: directional sentiment signals
- `mentions`, `unique_tweets`, `total_upvotes`: volume and engagement signals
- `trend_history`: independent UTC-day buzz scores, oldest to newest; minimum 7 values; the live final value describes today so far and can differ from the selected-period `buzz_score`; missing days are `0.0`

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.GetXTrendingStocks(new GetXTrendingStocksRequest
    {
        Limit = 20,
        Offset = 0,
        Type = TypeEnum.Stock,
    });
    // TODO: Handle 'response' of type IReadOnlyList<XTrendingStock>
}
catch (ApiException<GetXTrendingStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetXTrendingStocksRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/GetXTrendingStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[XTrendingStock](src/AdanosMarketSentimentApi/Models/XTrendingStock.cs)&gt;</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[GetXTrendingStocksError](src/AdanosMarketSentimentApi/Errors/GetXTrendingStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;XSearchResponse&gt; SearchXStocks(SearchXStocksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Search stocks by ticker, company name or alias in the X/Twitter universe. Results prioritize exact ticker matches first, then prefixes, then name/alias matches and include a compact `summary` block for the last 7 UTC calendar days.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.XTwitterStocks.SearchXStocks(new SearchXStocksRequest { Q = "tesla", Limit = 20 });
    // TODO: Handle 'response' of type XSearchResponse
}
catch (ApiException<SearchXStocksError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchXStocksRequest](src/AdanosMarketSentimentApi/Requests/XTwitterStocks/SearchXStocksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[XSearchResponse](src/AdanosMarketSentimentApi/Models/XSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AdanosMarketSentimentApi/Core/Exceptions/ApiException.cs)&lt;[SearchXStocksError](src/AdanosMarketSentimentApi/Errors/SearchXStocksError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

