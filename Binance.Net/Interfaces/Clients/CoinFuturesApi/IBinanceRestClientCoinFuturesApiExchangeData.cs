using Binance.Net.Enums;
using Binance.Net.Objects.Models.Futures;
using Binance.Net.Objects.Models.Spot;

namespace Binance.Net.Interfaces.Clients.CoinFuturesApi
{
    /// <summary>
    /// Binance COIN-M futures exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IBinanceRestClientCoinFuturesApiExchangeData
    {
        /// <summary>
        /// Pings the Binance Futures API
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#test-connectivity" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/ping
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>True if successful ping, false if no response</returns>
        Task<HttpResult<long>> PingAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the server time. This method can also determine the offset between server and local time for subsequent API calls
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#check-server-time" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/time
        /// </para>
        /// </summary>
        /// <param name="resetAutoTimestamp">["<c>resetAutoTimestamp</c>"] Whether the response should be used for a new auto timestamp calculation</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Server time</returns>
        Task<HttpResult<DateTime>> GetServerTimeAsync(bool resetAutoTimestamp = false, CancellationToken ct = default);

        /// <summary>
        /// Gets information about the exchange including rate limits and symbol list
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#exchange-information" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/exchangeInfo
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Exchange info</returns>
        Task<HttpResult<BinanceFuturesCoinExchangeInfo>> GetExchangeInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets the recent trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#recent-trades-list" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/trades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get recent trades for, for example `BTCUSD_PERP`</param>
        /// <param name="limit">["<c>limit</c>"] Result limit</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of recent trades</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets historical trades for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#old-trades-lookup" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/historicalTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get historical trades for, for example `BTCUSD_PERP`</param>
        /// <param name="limit">["<c>limit</c>"] Max amount of results, max 500</param>
        /// <param name="fromId">["<c>fromId</c>"] From which trade id on results should be retrieved</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of recent trades</returns>
        Task<HttpResult<IBinanceRecentTrade[]>> GetTradeHistoryAsync(string symbol, int? limit = null, long? fromId = null, CancellationToken ct = default);

        /// <summary>
        /// Gets compressed aggregate trades. Trades that fill at the same time, from the same order, with the same price will have the quantity aggregated.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#compressed-aggregate-trades-list" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/aggTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the trades for, for example `BTCUSD_PERP`</param>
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
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/klines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetKlinesAsync(string symbol, KlineInterval interval,
            DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets premium index kline data for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#premium-index-kline-data" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/premiumIndexKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<BinanceMarkIndexKline[]>> GetPremiumIndexKlinesAsync(string symbol, KlineInterval interval,
            DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets funding rate info for symbols that had FundingRateCap/FundingRateFloor/fundingIntervalHours adjustments
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#get-funding-rate-info" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/fundingInfo
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Funding rate info</returns>
        Task<HttpResult<BinanceFuturesFundingInfo[]>> GetFundingInfoAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets funding rate history for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#get-funding-rate-history-of-perpetual-futures" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/fundingRate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get funding rate history</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get funding rate history</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The funding rate history for the provided symbol</returns>
        Task<HttpResult<BinanceFuturesFundingRateHistory[]>> GetFundingRatesAsync(string symbol, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Top Trader Long/Short Ratio (Accounts)
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#top-trader-long-short-ratio-accounts" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/topLongShortAccountRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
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
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#top-trader-long-short-ratio-positions" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/topLongShortPositionRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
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
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#long-short-ratio" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/globalLongShortAccountRatio
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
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
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#mark-price-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/markPriceKlines
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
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
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#order-book" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/depth
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the order book for, for example `BTCUSD_PERP`</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The order book for the symbol</returns>
        Task<HttpResult<BinanceFuturesOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets mark price and funding rate for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#index-price-and-mark-price" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/premiumIndex
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="pair">["<c>pair</c>"] Filter by pair, for example `BTCUSD`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Mark price and funding rate data</returns>
        Task<HttpResult<BinanceFuturesCoinMarkPrice[]>> GetMarkPricesAsync(string? symbol = null, string? pair = null, CancellationToken ct = default);

        /// <summary>
        /// Gets candlestick data for the provided pair
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#continuous-contract-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/continuousKlines
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The symbol to get the data for, for example `BTCUSD`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<IBinanceKline[]>> GetContinuousContractKlinesAsync(string pair, ContractType contractType, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets candlestick data for the provided pair
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#index-price-kline-candlestick-data" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/indexPriceKlines
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The symbol to get the data for, for example `BTCUSD`</param>
        /// <param name="interval">["<c>interval</c>"] The candlestick timespan</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get candlestick data</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get candlestick data</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The candlestick data for the provided symbol</returns>
        Task<HttpResult<BinanceMarkIndexKline[]>> GetIndexPriceKlinesAsync(string pair, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Gets 24-hour ticker statistics
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#ticker24hr-price-change-statistics" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/ticker/24hr
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="pair">["<c>pair</c>"] Filter by pair, for example `BTCUSD`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Data over the last 24 hours</returns>
        Task<HttpResult<IBinance24HPrice[]>> GetTickersAsync(string? symbol = null, string? pair = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the best price/quantity on the order book for a symbol.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#symbol-order-book-ticker" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/ticker/bookTicker
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get book price for, for example `BTCUSD_PERP`</param>
        /// <param name="pair">["<c>pair</c>"] Filter by pair, for example `BTCUSD`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Book prices</returns>
        Task<HttpResult<BinanceFuturesBookPrice[]>> GetBookPricesAsync(string? symbol = null, string? pair = null, CancellationToken ct = default);

        /// <summary>
        /// Gets present open interest of a specific symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#open-interest" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/openInterest
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `BTCUSD_PERP`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Open Interest info</returns>
        Task<HttpResult<BinanceFuturesCoinOpenInterest>> GetOpenInterestAsync(string symbol, CancellationToken ct = default);

        /// <summary>
        /// Gets Open Interest History
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#open-interest-statistics" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/openInterestHist
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The pair to get the data for, for example `BTCUSD`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get open interest history</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get open interest history</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Open Interest History info</returns>
        Task<HttpResult<BinanceFuturesCoinOpenInterestHistory[]>> GetOpenInterestHistoryAsync(string pair, PeriodInterval period, ContractType? contractType = null, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Taker Buy/Sell Volume Ratio
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#taker-buy-sell-volume" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/takerBuySellVol
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The pair to get the data for, for example `BTCUSD`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time to get taker buy/sell volume ratio</param>
        /// <param name="endTime">["<c>endTime</c>"] End time to get taker buy/sell volume ratio</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Taker Buy/Sell Volume Ratio info</returns>
        Task<HttpResult<BinanceFuturesCoinBuySellVolumeRatio[]>> GetTakerBuySellVolumeRatioAsync(string pair, ContractType contractType, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets basis
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#basis" /><br />
        /// Endpoint:<br />
        /// GET /futures/data/basis
        /// </para>
        /// </summary>
        /// <param name="pair">["<c>pair</c>"] The pair to get the data for, for example `BTCUSD`</param>
        /// <param name="contractType">["<c>contractType</c>"] The contract type</param>
        /// <param name="period">["<c>period</c>"] The period timespan</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="startTime">["<c>startTime</c>"] Start time</param>
        /// <param name="endTime">["<c>endTime</c>"] End time</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Basis</returns>
        Task<HttpResult<BinanceFuturesBasis[]>> GetBasisAsync(string pair, ContractType contractType, PeriodInterval period, int? limit = null, DateTime? startTime = null, DateTime? endTime = null, CancellationToken ct = default);

        /// <summary>
        /// Gets prices for symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#symbol-price-ticker" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/ticker/price
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Retrieve for a symbol, for example `BTCUSD_PERP`</param>
        /// <param name="pair">["<c>pair</c>"] Retrieve prices for a specific pair, for example `BTCUSD`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of prices</returns>
        Task<HttpResult<BinanceFuturesCoinPrice[]>> GetPricesAsync(string? symbol = null, string? pair = null, CancellationToken ct = default);

        /// <summary>
        /// Gets index price constituents for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/market-data#query-index-price-constituents" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/constituents
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol name</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index price constituents</returns>
        Task<HttpResult<BinanceConstituents>> GetIndexPriceConstituentsAsync(string symbol, CancellationToken ct = default);
    }
}

