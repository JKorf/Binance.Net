using Binance.Net.Enums;
using Binance.Net.Objects.Models.Spot;
using Binance.Net.Objects.Models.Spot.Blvt;
using Binance.Net.Objects.Models.Spot.Convert;
using Binance.Net.Objects.Models.Spot.IsolatedMargin;
using Binance.Net.Objects.Models.Spot.Margin;

namespace Binance.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Binance Spot exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBinanceRestClientSpotApiExchangeData
    {
        /// <summary>
        /// Gets withdraw and deposit details per asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-wallet/api/rest-api/asset#asset-detail" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/asset/assetDetail
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Asset details keyed by asset name</returns>
        Task<HttpResult<Dictionary<string, BinanceAssetDetails>>> GetAssetDetailsAsync(int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets general product data available on Binance
        /// NOTE: This is not an official endpoint and might be changed or removed at any point by Binance
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Product data</returns>
        Task<HttpResult<BinanceProduct[]>> GetProductsAsync(CancellationToken ct = default);

        /// <summary>
        /// Pings the Binance API
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#ping" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ping
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if successful ping, false if no response</returns>
        Task<HttpResult<long>> PingAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the current Binance server time
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#time" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/time
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Server time</returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and symbol list
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#exchange-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="returnPermissionSets">["<c>showPermissionSets</c>"] Whether or not permission sets should be returned</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status, Trading, Halt or Break</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and information on the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#exchange-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get data for, for example `ETHUSDT`</param>
        /// <param name="returnPermissionSets">["<c>showPermissionSets</c>"] Whether or not permission sets should be returned</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(string symbol, bool? returnPermissionSets = null, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and information on the provided symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#exchange-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] Symbols to get data for, for example `ETHUSDT`</param>
        /// <param name="returnPermissionSets">["<c>showPermissionSets</c>"] Whether or not permission sets should be returned</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status, Trading, Halt or Break</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(IEnumerable<string> symbols, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and information on the provided symbol based on an account permission
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#exchange-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="permission">["<c>permissions</c>"] Account permission to filter symbols by</param>
        /// <param name="returnPermissionSets">["<c>showPermissionSets</c>"] Whether or not permission sets should be returned</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status, Trading, Halt or Break</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(PermissionType permission, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and information on the provided symbols based on account permissions
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#exchange-info" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="permissions">["<c>permissions</c>"] Account permissions to filter symbols by</param>
        /// <param name="returnPermissionSets">["<c>showPermissionSets</c>"] Whether or not permission sets should be returned</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status, Trading, Halt or Break</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(PermissionType[] permissions, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the status of the Binance platform
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-wallet/api/rest-api/others#system-status" /><br />
        /// Endpoint:<br />
        /// /sapi/v1/system/status
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The system status</returns>
        Task<HttpResult<BinanceSystemStatus>> GetSystemStatusAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the recent trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#get-trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/trades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get historical trades for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Result limit</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of recent trades</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the historical trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#historical-trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/historicalTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get recent trades for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Result limit</param>
        /// <param name="fromId">["<c>fromId</c>"] From which trade id on results should be retrieved</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of recent trades</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetTradeHistoryAsync(string symbol, int? limit = null, long? fromId = null, CancellationToken ct = default);

        /// <summary>
        /// Gets compressed, aggregate trades. Trades that fill at the same time, from the same order, with the same price will have the quantity aggregated.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#agg-trades" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/aggTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the trades for, for example `ETHUSDT`</param>
        /// <param name="fromId">["<c>fromId</c>"] ID to get aggregate trades from INCLUSIVE.</param>
        /// <param name="startTime">["<c>startTime</c>"] Time to start getting trades from</param>
        /// <param name="endTime">["<c>endTime</c>"] Time to stop getting trades from</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The aggregated trades list for the symbol</returns>
        Task<HttpResult<BinanceAggregatedTrade[]>> GetAggregatedTradeHistoryAsync(string symbol, long? fromId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets candlestick data for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#klines" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/klines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetKlinesAsync(string symbol, KlineInterval interval,
            DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets candlestick data for the provided symbol. Returns modified kline data optimized for candlestick chart presentation
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ui-klines" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/uiKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetUiKlinesAsync(string symbol, KlineInterval interval,
            DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the order book for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#depth" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/depth
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the order book for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The order book for the symbol</returns>
        Task<HttpResult<BinanceOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the current average price for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#avg-price" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/avgPrice
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Current average price information</returns>
        Task<HttpResult<BinanceAveragePrice>> GetCurrentAvgPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker24hr" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Data over the last 24 hours</returns>
        Task<HttpResult<IBinanceTick>> GetTickerAsync(string symbol,
            CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics for the provided symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker24hr" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] The symbols to get the data for, for example `ETHUSDT`</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Data over the last 24 hours</returns>
        Task<HttpResult<IBinanceTick[]>> GetTickersAsync(IEnumerable<string> symbols,
            SymbolStatusFilter? symbolStatus = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker24hr" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of data over the last 24 hours</returns>
        Task<HttpResult<IBinanceTick[]>> GetTickersAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets price change statistics for a trading day
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-trading-day" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/tradingDay
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="timeZone">["<c>timeZone</c>"] The timezone offset, for example -3 for UTC-3 or 5 for UTC+5</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Trading day ticker statistics</returns>
        Task<HttpResult<BinanceTradingDayTicker>> GetTradingDayTickerAsync(string symbol, string? timeZone = null, CancellationToken ct = default);

        /// <summary>
        /// Gets price change statistics for a trading day
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-trading-day" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/tradingDay
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] The symbols, for example `ETHUSDT`</param>
        /// <param name="timeZone">["<c>timeZone</c>"] The timezone offset, for example -3 for UTC-3 or 5 for UTC+5</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Trading day ticker statistics</returns>
        Task<HttpResult<BinanceTradingDayTicker[]>> GetTradingDayTickersAsync(IEnumerable<string> symbols, string? timeZone = null, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets ticker statistics over a rolling time window
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get data for, for example `ETHUSDT`</param>
        /// <param name="windowSize">["<c>windowSize</c>"] The window size to use</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Rolling-window ticker statistics</returns>
        Task<HttpResult<IBinance24HPrice>> GetRollingWindowTickerAsync(string symbol, TimeSpan? windowSize = null, CancellationToken ct = default);

        /// <summary>
        /// Gets ticker statistics over a rolling time window
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] The symbols to get data for, for example `ETHUSDT`</param>
        /// <param name="windowSize">["<c>windowSize</c>"] The window size to use</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Rolling-window ticker statistics</returns>
        Task<HttpResult<IBinance24HPrice[]>> GetRollingWindowTickersAsync(IEnumerable<string> symbols, TimeSpan? windowSize = null, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book for a symbol.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get book price for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Book price for the symbol</returns>
        Task<HttpResult<BinanceBookPrice>> GetBookPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book for a symbol.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] Symbols to get book price for, for example `ETHUSDT`</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of book prices</returns>
        Task<HttpResult<BinanceBookPrice[]>> GetBookPricesAsync(IEnumerable<string> symbols, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book for all symbols.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of book prices</returns>
        Task<HttpResult<BinanceBookPrice[]>> GetBookPricesAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the price of a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-price" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/price
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the price for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Price of symbol</returns>
        Task<HttpResult<BinancePrice>> GetPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets the prices for the provided symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-price" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/price
        /// </para>
        /// </summary>
        /// <param name="symbols">["<c>symbols</c>"] The symbols to get the price for, for example `ETHUSDT`</param>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of prices</returns>
        Task<HttpResult<BinancePrice[]>> GetPricesAsync(IEnumerable<string> symbols, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the prices for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#ticker-price" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/ticker/price
        /// </para>
        /// </summary>
        /// <param name="symbolStatus">["<c>symbolStatus</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of prices</returns>
        Task<HttpResult<BinancePrice[]>> GetPricesAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Gets all assets available for margin trading
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#get-all-margin-assets" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/allAssets
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>asset</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of margin assets</returns>
        Task<HttpResult<BinanceMarginAsset[]>> GetMarginAssetsAsync(string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Gets all asset pairs available for margin trading
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#get-all-cross-margin-pairs" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/allPairs
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of margin pairs</returns>
        Task<HttpResult<BinanceMarginPair[]>> GetMarginSymbolsAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the margin price index for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#query-margin-priceindex" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/priceIndex
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Margin price index</returns>
        Task<HttpResult<BinanceMarginPriceIndex>> GetMarginPriceIndexAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets isolated margin symbol information
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#get-all-isolated-margin-symbol" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/isolated/allPairs
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Isolated margin symbols</returns>
        Task<HttpResult<BinanceIsolatedMarginSymbol[]>> GetIsolatedMarginSymbolsAsync(string? symbol = null, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets historical leveraged token kline data
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/products/derivatives-trading-usds-futures/change-log#2020-09-16" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/lvtKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The leveraged token symbol</param>
        /// <param name="interval">["<c>interval</c>"] Kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Number of results</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Historical leveraged token kline data</returns>
        Task<HttpResult<BinanceBlvtKline[]>> GetLeveragedTokensHistoricalKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets cross margin collateral ratios
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#cross-margin-collateral-ratio" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/crossMarginCollateralRatio
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Cross margin collateral ratios</returns>
        Task<HttpResult<BinanceCrossMarginCollateralRatio[]>> GetCrossMarginCollateralRatioAsync(int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets futures hourly interest rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/borrow-repay#get-future-hourly-interest-rate" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/next-hourly-interest-rate
        /// </para>
        /// </summary>
        /// <param name="assets">["<c>assets</c>"] Assets, for example `ETH`</param>
        /// <param name="isolated">["<c>isIsolated</c>"] Whether to query isolated margin (otherwise cross margin)</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Hourly interest rates for the provided assets</returns>
        Task<HttpResult<BinanceFuturesInterestRate[]>> GetFutureHourlyInterestRateAsync(IEnumerable<string> assets, bool isolated, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets cross and isolated margin delist schedules
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#get-delist-schedule" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/delist-schedule
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Cross and isolated margin delist schedules</returns>
        Task<HttpResult<BinanceMarginDelistSchedule[]>> GetMarginDelistScheduleAsync(int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the assets which are currently restricted for margin trading. Assets in the open long restricted list can only be sold, not bought. Assets in the max collateral exceeded list have reached the platform wide collateral cap and can no longer be transfered in
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#get-margin-restricted-assets" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/restricted-asset
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Margin restricted assets</returns>
        Task<HttpResult<BinanceMarginRestrictedAssets>> GetMarginRestrictedAssetsAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets isolated margin tier data
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#query-isolated-margin-tier-data" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/isolatedMarginTier
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get, for example `ETHUSDT`</param>
        /// <param name="tier">["<c>tier</c>"] Tier level to filter by</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Isolated margin tier data</returns>
        Task<HttpResult<BinanceIsolatedMarginTierData[]>> GetIsolatedMarginTierDataAsync(string symbol, int? tier = null, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets margin available inventory
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#query-margin-available-inventory" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/available-inventory
        /// </para>
        /// </summary>
        /// <param name="type">["<c>type</c>"] The margin type to query for</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Available margin inventory for the specified type</returns>
        Task<HttpResult<BinanceMarginAvailableInventory>> GetMarginAvailableInventoryAsync(MarginInventoryType type, CancellationToken ct = default);

        /// <summary>
        /// Gets liability coin leverage brackets in cross margin pro mode
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-margin-trading/api/rest-api/market-data#query-liability-coin-leverage-bracket-in-cross-margin-pro-mode" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/margin/leverageBracket
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Liability coin leverage brackets</returns>
        Task<HttpResult<BinanceCrossMarginProLiabilityCoinLeverageBracket[]>> GetLiabilityCoinLeverageBracketInCrossMarginProModeAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets all convert pairs
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-convert/api/rest-api/market-data#list-all-convert-pairs" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/convert/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="quoteAsset">["<c>fromAsset</c>"] Quote asset, for example `ETH`</param>
        /// <param name="baseAsset">["<c>toAsset</c>"] Base asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Convert asset pairs</returns>
        Task<HttpResult<BinanceConvertAssetPair[]>> GetConvertListAllPairsAsync(string? quoteAsset = null, string? baseAsset = null, CancellationToken ct = default);

        /// <summary>
        /// Gets quantity precision per asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-convert/api/rest-api/market-data#query-order-quantity-precision-per-asset" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/convert/assetInfo
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Quantity precision settings per asset</returns>
        Task<HttpResult<BinanceConvertQuantityPrecisionAsset[]>> GetConvertQuantityPrecisionPerAssetAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets spot symbol delist schedules
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-wallet/api/rest-api/others#get-symbols-delist-schedule-for-spot" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/spot/delist-schedule
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Spot symbol delist schedules</returns>
        Task<HttpResult<BinanceDelistSchedule[]>> GetDelistScheduleAsync(int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Get order execution rules, checked at the moment the order would execute
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/general#execution-rules" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/executionRules<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">Filter by symbol</param>
        /// <param name="status">Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BinanceExecutionRules[]>> GetExecutionRulesAsync(string? symbol = null, SymbolStatus? status = null, CancellationToken ct = default);

        /// <summary>
        /// Get reference price for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#reference-price" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/referencePrice<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BinanceReferencePrice>> GetReferencePriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Get reference price calculation info for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/rest-api/market#reference-price-calculation" /><br />
        /// Endpoint:<br />
        /// GET /api/v3/referencePrice/calculation<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="symbolStatus">["<c>status</c>"] Filter by symbol status</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<BinanceReferencePriceCalculation>> GetReferencePriceCalculationAsync(string symbol, SymbolStatus? symbolStatus = null, CancellationToken ct = default);

        /// <summary>
        /// Get asset tags (requires authentication)
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-wallet/api/rest-api/asset#get-spot-asset-tags" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/spot/asset/tags<br />
        /// </para>
        /// </summary>
        /// <param name="tag"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        Task<HttpResult<BinanceAssetTags[]>> GetAssetTagsAsync(string? tag = null, CancellationToken ct = default);
    }
}


