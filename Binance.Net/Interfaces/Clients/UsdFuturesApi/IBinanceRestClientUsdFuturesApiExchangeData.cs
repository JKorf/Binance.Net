using Binance.Net.Enums;
using Binance.Net.Objects.Models.Futures;
using Binance.Net.Objects.Models.Spot;

namespace Binance.Net.Interfaces.Clients.UsdFuturesApi
{
    /// <summary>
    /// Binance USD-M futures exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBinanceRestClientUsdFuturesApiExchangeData
    {
        /// <summary>
        /// Pings the Binance Futures API
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#test-connectivity" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/ping
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if successful ping, false if no response</returns>
        Task<HttpResult<long>> PingAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the server time. This method can also determine the offset between server and local time for subsequent API calls
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#check-server-time" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/time
        /// </para>
        /// </summary>
        /// <param name="resetAutoTimestamp">Whether the response should be used for a new auto timestamp calculation</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Server time</returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(bool resetAutoTimestamp = false, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and symbol list
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#exchange-information" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceFuturesUsdtExchangeInfo>> GetExchangeInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets klines for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/klines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Kline data for the symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets premium index klines for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#premium-index-kline-data" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/premiumIndexKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The kline interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Premium index kline data for the symbol</returns>
        Task<HttpResult<BinanceMarkIndexKline[]>> GetPremiumIndexKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets funding rate info for symbols that had FundingRateCap/FundingRateFloor/fundingIntervalHours adjustments
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#get-funding-rate-info" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/fundingInfo
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Funding rate info</returns>
        Task<HttpResult<BinanceFuturesFundingInfo[]>> GetFundingInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Get funding rate history for the provided symbol or for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#get-funding-rate-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/fundingRate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`. Or null to get the data for all symbols</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get funding rate history</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get funding rate history</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results. Default 100, max 1000</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The funding rate history for the provided symbol</returns>
        Task<HttpResult<BinanceFuturesFundingRateHistory[]>> GetFundingRatesAsync(string? symbol, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Top Trader Long/Short Ratio (Accounts)
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#top-trader-long-short-ratio-accounts" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/topLongShortAccountRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get top trader long/short ratio (accounts)</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get top trader long/short ratio (accounts)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Top Trader Long/Short Ratio (Accounts) info</returns>
        Task<HttpResult<BinanceFuturesLongShortRatio[]>> GetTopLongShortAccountRatioAsync(string symbol, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Top Trader Long/Short Ratio (Positions)
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#top-trader-long-short-ratio-positions" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/topLongShortPositionRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get top trader long/short ratio (positions)</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get top trader long/short ratio (positions)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Top Trader Long/Short Ratio (Positions) info</returns>
        Task<HttpResult<BinanceFuturesLongShortRatio[]>> GetTopLongShortPositionRatioAsync(string symbol, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Global Long/Short Ratio (Accounts)
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#long-short-ratio" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/globalLongShortAccountRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get global long/short ratio (accounts)</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get global long/short ratio (accounts)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Global Long/Short Ratio (Accounts) info</returns>
        Task<HttpResult<BinanceFuturesLongShortRatio[]>> GetGlobalLongShortAccountRatioAsync(string symbol, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Kline/candlestick bars for the mark price of a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#mark-price-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/markPriceKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The interval of the klines</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time</param>
        /// <param name="endTime">["<c>endTime</c>"] End time</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Mark price kline data</returns>
        Task<HttpResult<BinanceMarkIndexKline[]>> GetMarkPriceKlinesAsync(string symbol, KlineInterval interval, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the order book for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#order-book" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/depth
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the order book for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The order book for the symbol</returns>
        Task<HttpResult<BinanceFuturesOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the RPI (Retail Price Improvement) order book for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#rpi-order-book" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/rpiDepth
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the order book for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The order book for the symbol</returns>
        Task<HttpResult<BinanceFuturesOrderBook>> GetRpiOrderBookAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets the most recent trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#recent-trades-list" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/trades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get trades for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] Max amount of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Recent trades for the symbol</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets trade history for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#old-trades-lookup" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/historicalTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get trades for, for example `ETHUSDT`</param>
        /// <param name="limit">["<c>limit</c>"] The max amount of results, max 500</param>
        /// <param name="fromId">["<c>fromId</c>"] Return trades after this trade id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Trade history for the symbol</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetTradeHistoryAsync(string symbol, int? limit = null, long? fromId = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets mark price and funding rate for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#mark-price" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/premiumIndex
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Mark price and funding rate data</returns>
        Task<HttpResult<BinanceFuturesMarkPrice>> GetMarkPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets mark price and funding rate for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#mark-price" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/premiumIndex
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Mark price and funding rate data</returns>
        Task<HttpResult<BinanceFuturesMarkPrice[]>> GetMarkPricesAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#ticker24hr-price-change-statistics" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Data over the last 24 hours</returns>
        Task<HttpResult<IBinance24HPrice>> GetTickerAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#ticker24hr-price-change-statistics" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Data over the last 24 hours</returns>
        Task<HttpResult<IBinance24HPrice[]>> GetTickersAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book for a symbol.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#symbol-order-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get book price for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Book price for the symbol</returns>
        Task<HttpResult<BinanceBookPrice>> GetBookPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#symbol-order-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of book prices</returns>
        Task<HttpResult<BinanceBookPrice[]>> GetBookPricesAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets present open interest for a specific symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#open-interest" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/openInterest
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Open Interest info</returns>
        Task<HttpResult<BinanceFuturesOpenInterest>> GetOpenInterestAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets Open Interest History
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#open-interest-statistics" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/openInterestHist
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get open interest history</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get open interest history</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Open Interest History info</returns>
        Task<HttpResult<BinanceFuturesOpenInterestHistory[]>> GetOpenInterestHistoryAsync(string symbol, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Taker Buy/Sell Volume Ratio
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#taker-buy-sell-volume" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/takerlongshortRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get taker buy/sell volume ratio</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get taker buy/sell volume ratio</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Taker Buy/Sell Volume Ratio info</returns>
        Task<HttpResult<BinanceFuturesBuySellVolumeRatio[]>> GetTakerBuySellVolumeRatioAsync(string symbol, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets composite index info
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#composite-index-symbol-information" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/indexInfo
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<BinanceFuturesCompositeIndexInfo[]>> GetCompositeIndexInfoAsync(
            string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the price of a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#symbol-price-ticker-v2" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v2/ticker/price
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the price for, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Price of symbol</returns>
        Task<HttpResult<BinancePrice>> GetPriceAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets the prices for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#symbol-price-ticker-v2" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v2/ticker/price
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of prices</returns>
        Task<HttpResult<BinancePrice[]>> GetPricesAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets candlestick data for the provided pair
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#continuous-contract-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/continuousKlines
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetContinuousContractKlinesAsync(string pair, ContractType contractType, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets kline/candlestick data for the index price of a pair
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#index-price-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/indexPriceKlines
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetIndexPriceKlinesAsync(string pair, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets asset indexes for Multi-Assets mode for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#asset-index" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/assetIndex
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Asset indexes</returns>
        Task<HttpResult<BinanceFuturesAssetIndex[]>> GetAssetIndexesAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets asset index for Multi-Assets mode for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#asset-index" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/assetIndex
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Asset index for the symbol</returns>
        Task<HttpResult<BinanceFuturesAssetIndex>> GetAssetIndexAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets compressed aggregate trades. Trades that fill at the same time, from the same order, with the same price will have the quantity aggregated.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#compressed-aggregate-trades-list" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/aggTrades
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
        /// Gets basis data
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#basis" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/basis
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>pair</c>"] The pair to get the data for, for example `ETHUSDT`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time</param>
        /// <param name="endTime">["<c>endTime</c>"] End time</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Basis data</returns>
        Task<HttpResult<BinanceFuturesBasis[]>> GetBasisAsync(string symbol, ContractType contractType, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets convert symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/convert#list-all-convert-pairs" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/convert/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="fromAsset">["<c>fromAsset</c>"] From asset</param>
        /// <param name="toAsset">["<c>toAsset</c>"] To asset</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Convert symbols</returns>
        Task<HttpResult<BinanceFuturesConvertSymbol[]>> GetConvertSymbolsAsync(string? fromAsset = null, string? toAsset = null, CancellationToken ct = default);

        /// <summary>
        /// Gets index price constituents for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#query-index-price-constituents" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/constituents
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index price constituents</returns>
        Task<HttpResult<BinanceConstituents>> GetIndexPriceConstituentsAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets insurance fund balance snapshot for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#query-insurance-fund-balance-snapshot" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/insuranceBalance
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Insurance fund balance snapshot</returns>
        Task<HttpResult<BinanceInsuranceFundBalance>> GetInsuranceFundBalancesAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets insurance fund balance snapshots for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#query-insurance-fund-balance-snapshot" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/insuranceBalance
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Insurance fund balance snapshots</returns>
        Task<HttpResult<BinanceInsuranceFundBalance[]>> GetInsuranceFundBalancesAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets ADL risk rating for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#adl-risk" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/symbolAdlRisk
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>ADL risk rating</returns>
        Task<HttpResult<BinanceSymbolAdlRate>> GetSymbolAdlRiskRatingAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets ADL risk ratings for all symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#adl-risk" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/symbolAdlRisk
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>ADL risk ratings</returns>
        Task<HttpResult<BinanceSymbolAdlRate[]>> GetSymbolAdlRiskRatingsAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets trading schedule for TradFi perps
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/market-data#trading-schedule" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/tradingSchedule
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Trading schedule</returns>
        Task<HttpResult<BinanceTradingSchedule>> GetTradingScheduleAsync(CancellationToken ct = default);
    }
}

