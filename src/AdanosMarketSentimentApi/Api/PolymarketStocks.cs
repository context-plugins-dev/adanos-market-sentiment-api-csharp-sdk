using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AdanosMarketSentimentApi.Core;
using AdanosMarketSentimentApi.Core.Exceptions;
using AdanosMarketSentimentApi.Core.Models;
using AdanosMarketSentimentApi.Core.Request;
using AdanosMarketSentimentApi.Core.Response;
using AdanosMarketSentimentApi.Errors;
using AdanosMarketSentimentApi.Models;
using AdanosMarketSentimentApi.Requests.PolymarketStocks;

namespace AdanosMarketSentimentApi.Api;

/// <summary>
/// Stock-related prediction markets on Polymarket. Signals come from trades, prices, liquidity and order books. Activity is counted in trades and markets (<c>trade_count</c>, <c>market_count</c>).
/// </summary>
public sealed class PolymarketStocks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal PolymarketStocks(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Compare stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketCompareResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ComparePolymarketStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Compare up to 10 stock or ETF tickers side by side using Polymarket market activity.
    /// <para>
    /// Use it for watchlists: one compact row per ticker.
    /// Results are sorted by <c>buzz_score</c> descending and include <c>trend</c>, <c>trend_history</c>, <c>trade_count</c>, <c>market_count</c>, <c>current_market_count</c>, <c>unique_traders</c>, <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c> and <c>total_liquidity</c>.
    /// <c>trend</c> is flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// Each requested ticker gets one row. Tickers are Instrument Graph keys, as on <c>/stock/{ticker}</c>; keys used before the Graph switch are not rewritten. Keys without activity in the period, including keys that are not Graph keys, return zeroed metrics. Keys that are not Graph keys have no company name; use <c>/search</c> to find a key.
    /// </para>
    /// </remarks>
    public Task<PolymarketCompareResponse> ComparePolymarketStocks(ComparePolymarketStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/compare"),
            [],
            [new Param("tickers", request.Tickers), new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketCompareResponse>(),
            ComparePolymarketStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Market sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketMarketSentimentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketMarketSentimentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns one reading for all stock-related Polymarket activity: overall buzz, sentiment split, activity trend, breadth and the <c>drivers</c> behind it, ranked by <c>buzz_score</c>.
    /// <para>
    /// Here <c>buzz_score</c> compares overall Polymarket stock-market activity with its own trailing 90-day baseline:
    /// - around <c>50</c> = normal market activity
    /// - higher = more active than usual
    /// - lower = quieter than usual
    /// </para>
    /// <para>
    /// <c>trend</c> is flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today).
    /// </para>
    /// <para>
    /// Use <c>sentiment_score</c>, <c>bullish_pct</c> and <c>bearish_pct</c> for direction.
    /// </para>
    /// </remarks>
    public Task<PolymarketMarketSentimentResponse> GetPolymarketMarketSentiment(GetPolymarketMarketSentimentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/polymarket/stocks/v1/market-sentiment"),
            [],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketMarketSentimentResponse>(),
            GetPolymarketMarketSentimentError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dataset statistics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketStatsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns high-level database coverage metrics for the Polymarket stock dataset.
    /// <para>
    /// Use this endpoint to understand how much market activity is indexed:
    /// - total aggregated trade activity
    /// - total distinct markets captured
    /// - unique stock tickers with indexed Polymarket market rows
    /// - currently open markets and tickers
    /// - today's UTC trade activity, traded markets and traded tickers
    /// - supported ticker count from the reference universe
    /// </para>
    /// </remarks>
    public Task<PolymarketStatsResponse> GetPolymarketStats(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/stats"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketStatsResponse>(),
            GetPolymarketStatsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stock sentiment
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketStockDetailResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketStockError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Polymarket-based sentiment and activity for one stock ticker.
    /// <para>
    /// The response combines:
    /// - Period metrics for the date window defined by <c>from</c>/<c>to</c>.
    /// - Representative market-level evidence in <c>top_mentions</c>.
    /// - A compact current market read in <c>pulse</c>.
    /// </para>
    /// <para>
    /// <b>Fields:</b>
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: outcome-aware sentiment derived from Polymarket market prices and outcomes
    /// - <c>buzz_score</c>: normalized activity score for the selected period; both bullish and bearish activity can increase buzz
    /// - <c>trend</c>: recent flow momentum, comparing the current 3 UTC days with the previous 3 UTC days using trades, volume, market breadth and liquidity; this is not stock price movement
    /// - <c>trade_count</c>, <c>market_count</c>, <c>unique_traders</c>, <c>total_liquidity</c>: period activity, breadth, observed participation and liquidity
    /// - <c>daily_trend</c>: daily activity and sentiment values for the selected window
    /// - <c>top_mentions</c>: representative Polymarket markets behind the ticker-level signals, including market-level <c>sentiment_score</c> and <c>buzz_score</c>
    /// - <c>pulse</c>: compact current interpretation from the latest stored open-market snapshots
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - <c>pulse</c> describes the current state and does not repeat the aggregate fields. Use <c>top_mentions</c> for concrete market examples.
    /// - <c>top_mentions</c> includes only markets observed active/open in the selected period; ranking prioritizes outcome-aware directional evidence, keeps opposing signals visible when present, then uses trade count, market status, volume and liquidity as tie-breakers.
    /// - Prices, volume and liquidity in <c>top_mentions</c> come from the selected in-period snapshot, not necessarily the latest live market state.
    /// - <c>active</c> indicates whether the market is currently open, so older in-period evidence can now be inactive, resolved or expired.
    /// - <c>market_status</c> can be <c>tradable</c>, <c>open</c>, <c>resolved</c>, <c>expired</c> or <c>inactive</c>.
    /// - For windows longer than snapshot retention, aggregate metrics still come from daily aggregates, while <c>top_mentions</c> is limited to retained market snapshots.
    /// - <c>ticker</c> is an Instrument Graph key: a stock's company key (<c>SKHY</c> for SK hynix, <c>BNY</c>), an ETF's product key (<c>EWG</c>). Use <c>/search</c> to find a key by name or listing symbol.
    /// - Returns <c>200</c> with <c>found: false</c> when the key is a Graph key but this service has no qualifying data in the requested window. Returns <c>404</c> when the key is not a Graph key, including keys used before the Graph switch (for example <c>BK</c>, <c>DAX</c>); there is no fallback or redirect. Returns <c>503</c> when the key lookup is unavailable.
    /// </para>
    /// </remarks>
    public Task<PolymarketStockDetailResponse> GetPolymarketStock(GetPolymarketStockRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/stock/{ticker}"),
            [new TemplateParam("ticker", request.Ticker)],
            [new Param("from", request.From), new Param("to", request.To)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketStockDetailResponse>(),
            GetPolymarketStockError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Raw mentions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketRawMentionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketStockRawMentionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns raw Polymarket market snapshot rows for a specific ticker within the live raw-data retention window.
    /// <b>Professional account required.</b> Free and Hobby accounts cannot use this endpoint.
    /// <para>
    /// <b>Use this endpoint when you need:</b>
    /// - original market questions, prices, liquidity, volume, trade counters and timestamps
    /// - outcome-aware market price sentiment for individual snapshot rows
    /// - repeated snapshots for the same market over time
    /// </para>
    /// <para>
    /// <b>Notes:</b>
    /// - Use <c>from</c> and <c>to</c> for explicit UTC date windows
    /// - Results are ordered newest first and support deterministic <c>offset</c> + <c>limit</c> pagination
    /// - Graph keys with no rows return <c>200</c> with <c>results=[]</c>
    /// - keys that are not Graph keys return <c>404</c>, regardless of the requested window or offset; <c>503</c> when the key lookup is unavailable
    /// - The same <c>condition_id</c> can appear multiple times across different <c>fetched_at</c> snapshots
    /// - <c>active</c> indicates whether the market is currently open, using the latest stored state for that <c>condition_id</c>; <c>market_status</c> compactly distinguishes <c>tradable</c>, <c>open</c>, <c>resolved</c>, <c>expired</c> and <c>inactive</c>
    /// - <c>buy_trades</c> and <c>sell_trades</c> are activity counters, not bullish/bearish sentiment
    /// </para>
    /// </remarks>
    public Task<PolymarketRawMentionsResponse> GetPolymarketStockRawMentions(GetPolymarketStockRawMentionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/polymarket/stocks/v1/stock/{ticker}/mentions"),
            [new TemplateParam("ticker", request.Ticker)],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketRawMentionsResponse>(),
            GetPolymarketStockRawMentionsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending countries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PolymarketTrendingCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketTrendingCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the countries with the strongest aggregated Polymarket prediction-market activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>trade_count</c>, <c>market_count</c>, <c>unique_traders</c>, <c>total_liquidity</c>: activity, breadth, observed participation and liquidity signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: outcome-aware market sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the country result
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PolymarketTrendingCountry>> GetPolymarketTrendingCountries(GetPolymarketTrendingCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/polymarket/stocks/v1/trending/countries"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PolymarketTrendingCountry>>(),
            GetPolymarketTrendingCountriesError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending sectors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PolymarketTrendingSector"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketTrendingSectorsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the sectors with the strongest aggregated Polymarket prediction-market activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking
    /// - <c>trend</c>: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>trade_count</c>, <c>market_count</c>, <c>unique_traders</c>, <c>total_liquidity</c>: activity, breadth, observed participation and liquidity signals
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: outcome-aware market sentiment signals
    /// - <c>top_tickers</c>: up to 5 tickers driving the sector result
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PolymarketTrendingSector>> GetPolymarketTrendingSectors(GetPolymarketTrendingSectorsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi(
                "/polymarket/stocks/v1/trending/sectors"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PolymarketTrendingSector>>(),
            GetPolymarketTrendingSectorsError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Trending stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PolymarketTrendingStock"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetPolymarketTrendingStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the stocks with the strongest Polymarket prediction-market activity in the selected period, ranked by <c>buzz_score</c>.
    /// <para>
    /// <b>Includes:</b>
    /// - <c>buzz_score</c>: normalized 0-100 activity score used for ranking; bullish and bearish market activity can both rank highly
    /// - <c>trend</c>: flow momentum over the current 3 UTC days vs previous 3 UTC days using trades, volume, market breadth and liquidity; not price movement. For <c>from</c>/<c>to</c>, anchors at <c>to</c> (or now when <c>to</c> is today)
    /// - <c>sentiment_score</c>, <c>bullish_pct</c>, <c>bearish_pct</c>: outcome-aware market sentiment signals
    /// - <c>trade_count</c>, <c>market_count</c>, <c>unique_traders</c>, <c>total_liquidity</c>: activity, breadth, observed participation and liquidity signals
    /// - <c>trend_history</c>: independent UTC-day buzz scores, oldest to newest; minimum 7 values. For a closed single-day window with an available final Daily score, the final value equals <c>buzz_score</c>; live and multi-day values can differ. Missing days are <c>0.0</c>
    /// </para>
    /// </remarks>
    public Task<IReadOnlyList<PolymarketTrendingStock>> GetPolymarketTrendingStocks(GetPolymarketTrendingStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/trending"),
            [],
            [
                new Param("from", request.From),
                new Param("to", request.To),
                new Param("limit", request.Limit),
                new Param("offset", request.Offset),
                new Param("type", request.Type),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PolymarketTrendingStock>>(),
            GetPolymarketTrendingStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search stocks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolymarketSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SearchPolymarketStocksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Search the Instrument Graph's stocks and ETFs by key, company name, alias or listing symbol, then enrich the matches with Polymarket activity. <c>ticker</c> is the Graph key every Polymarket endpoint accepts (a stock's company key, an ETF's product key); a listing symbol such as <c>HXSCL</c> finds its company here but is not accepted by other endpoints. Results prioritize exact key matches first, then prefixes, then name/alias matches, with Polymarket trade counts breaking ties, and include a compact <c>summary</c> block for the last 7 UTC calendar days.
    /// </remarks>
    public Task<PolymarketSearchResponse> SearchPolymarketStocks(SearchPolymarketStocksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultAdanosMarketSentimentApiDocumentationHealthCheckApi("/polymarket/stocks/v1/search"),
            [],
            [new Param("q", request.Q), new Param("limit", request.Limit)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolymarketSearchResponse>(),
            SearchPolymarketStocksError.Response,
            _auth.ApiKeyAuth,
            requestOptions,
            cancellationToken);
}
