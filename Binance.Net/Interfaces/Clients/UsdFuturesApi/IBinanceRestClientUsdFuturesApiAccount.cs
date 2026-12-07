using Binance.Net.Enums;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Futures;

namespace Binance.Net.Interfaces.Clients.UsdFuturesApi
{
    /// <summary>
    /// Binance USD-M futures account endpoints. Account endpoints include balance info, withdraw/deposit info, and account settings.
    /// </summary>
    public interface IBinanceRestClientUsdFuturesApiAccount
    {
        /// <summary>
        /// Deprecated. Use <c>Trading.GetPositionsAsync</c> instead.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#position-information-v2" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v2/positionRisk
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of positions</returns>
        Task<HttpResult<BinancePositionDetailsUsdt[]>> GetPositionInformationAsync(string? symbol = null,
            long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Changes user position mode (Hedge Mode or One-way Mode) for every symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#change-position-mode" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/positionSide/dual
        /// </para>
        /// </summary>
        /// <param name="dualPositionSide">["<c>dualPositionSide</c>"] User position mode</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Whether the request was successful</returns>
        Task<HttpResult<BinanceResult>> ModifyPositionModeAsync(bool dualPositionSide, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets user position mode (Hedge Mode or One-way Mode) for every symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-current-position-mode" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/positionSide/dual
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Whether the request was successful</returns>
        Task<HttpResult<BinanceFuturesPositionMode>> GetPositionModeAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Requests to change the initial leverage of the given symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#change-initial-leverage" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/leverage
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to change the initial leverage for, for example `ETHUSDT`</param>
        /// <param name="leverage">["<c>leverage</c>"] The amount of initial leverage to change to</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Result of the initial leverage change request</returns>
        Task<HttpResult<BinanceFuturesInitialLeverageChangeResult>> ChangeInitialLeverageAsync(string symbol, int leverage, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Change the margin type for an open position
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#change-margin-type" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/marginType
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to change the position type for, for example `ETHUSDT`</param>
        /// <param name="marginType">["<c>marginType</c>"] The type of margin to use</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Whether the request was successful</returns>
        Task<HttpResult<BinanceFuturesChangeMarginTypeResult>> ChangeMarginTypeAsync(string symbol, FuturesMarginType marginType, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Change the margin on an open position
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#modify-isolated-position-margin" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/positionMargin
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to adjust the position margin for, for example `ETHUSDT`</param>
        /// <param name="amount">["<c>amount</c>"] The amount of margin to be used</param>
        /// <param name="type">["<c>type</c>"] Whether to reduce or add margin to the position</param>
        /// <param name="positionSide">["<c>positionSide</c>"] Default BOTH for One-way Mode ; LONG or SHORT for Hedge Mode. It must be sent with Hedge Mode.</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The new position margin</returns>
        Task<HttpResult<BinanceFuturesPositionMarginResult>> ModifyPositionMarginAsync(string symbol, decimal amount, FuturesMarginChangeDirectionType type, PositionSide? positionSide = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Requests the margin change history for a specific symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#get-position-margin-change-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/positionMargin/history
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get margin history for, for example `ETHUSDT`</param>
        /// <param name="type">["<c>type</c>"] Filter the history by the direction of margin change</param>
        /// <param name="startTime">["<c>startTime</c>"] Margin changes newer than this date will be retrieved</param>
        /// <param name="endTime">["<c>endTime</c>"] Margin changes older than this date will be retrieved</param>
        /// <param name="limit">["<c>limit</c>"] The max number of results</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of all margin changes for the symbol</returns>
        Task<HttpResult<BinanceFuturesMarginChangeHistoryResult[]>> GetMarginChangeHistoryAsync(string symbol, FuturesMarginChangeDirectionType? type = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the income history for the futures account
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-income-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/income
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get income history from, for example `ETHUSDT`</param>
        /// <param name="incomeType">["<c>incomeType</c>"] The income type filter to apply to the request</param>
        /// <param name="startTime">["<c>startTime</c>"] Time to start getting income history from</param>
        /// <param name="endTime">["<c>endTime</c>"] Time to stop getting income history from</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The income history for the futures account</returns>
        Task<HttpResult<BinanceFuturesIncomeHistory[]>> GetIncomeHistoryAsync(string? symbol = null, string? incomeType = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Notional and Leverage Brackets.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#notional-and-leverage-brackets" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/leverageBracket
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get the data for, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Notional and Leverage Brackets</returns>
        Task<HttpResult<BinanceFuturesSymbolBracket[]>> GetBracketsAsync(string? symbol = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets position ADL quantile estimations
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#position-adl-quantile-estimation" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/adlQuantile
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Only get for this symbol, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Position ADL quantile estimations</returns>
        Task<HttpResult<BinanceFuturesQuantileEstimation[]>> GetPositionAdlQuantileEstimationAsync(
            string? symbol = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets account information, including positions and balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#account-information-v2" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v2/account
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Account information</returns>
        Task<HttpResult<BinanceFuturesAccountInfo>> GetAccountInfoV2Async(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets account information, including positions and balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#account-information-v3" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v3/account
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Account information</returns>
        Task<HttpResult<BinanceFuturesAccountInfoV3>> GetAccountInfoV3Async(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets account balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#futures-account-balance-v3" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v3/balance
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The account information</returns>
        Task<HttpResult<BinanceUsdFuturesAccountBalance[]>> GetBalancesAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets user multi-assets mode (Multi-Assets Mode or Single-Asset Mode) for every symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-current-multi-assets-mode" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/multiAssetsMargin
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Multi asset mode</returns>
        Task<HttpResult<BinanceFuturesMultiAssetMode>> GetMultiAssetsModeAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Sets user multi-assets mode (Multi-Assets Mode or Single-Asset Mode) for every symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#change-multi-assets-mode" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/multiAssetsMargin
        /// </para>
        /// </summary>
        /// <param name="enabled">["<c>enabled</c>"] Enabled or not</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Whether the request was successful</returns>
        Task<HttpResult<BinanceResult>> SetMultiAssetsModeAsync(bool enabled, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the current status of the trading rules for the account
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#futures-trading-quantitative-rules-indicators" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/apiTradingStatus
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of trading rules status per symbol</returns>
        Task<HttpResult<BinanceFuturesTradingStatus>> GetTradingStatusAsync(int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets account commission rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#user-commission-rate" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/commissionRate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>User commission rate information</returns>
        Task<HttpResult<BinanceFuturesAccountUserCommissionRate>> GetUserCommissionRateAsync(string symbol, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Start a user stream. The resulting listen key can be used to subscribe to the user stream using the socket client. The stream will close after 60 minutes unless <see cref="KeepAliveUserStreamAsync">KeepAliveUserStreamAsync</see> is called.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/user-data-streams#start-user-data-stream" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/listenKey
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Listen key for the user stream</returns>
        Task<HttpResult<string>> StartUserStreamAsync(CancellationToken ct = default);

        /// <summary>
        /// Keeps the user stream alive. This should be called every 30 minutes to prevent the user stream from being stopped
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/user-data-streams#keepalive-user-data-stream" /><br />
        /// Endpoint:<br />
        /// PUT /fapi/v1/listenKey
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] The listen key to keep alive</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>A successful response</returns>
        Task<HttpResult> KeepAliveUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Stops the user stream; no updates will be sent anymore
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/user-data-streams#close-user-data-stream" /><br />
        /// Endpoint:<br />
        /// DELETE /fapi/v1/listenKey
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenKey</c>"] The listen key to stop</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>A successful response</returns>
        Task<HttpResult> StopUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Gets download id for downloading transaction history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-download-id-for-futures-transaction-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/income/asyn
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Start time of the data to download</param>
        /// <param name="endTime">["<c>endTime</c>"] End time of the data to download</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download id information</returns>
        Task<HttpResult<BinanceFuturesDownloadIdInfo>> GetDownloadIdForTransactionHistoryAsync(DateTime startTime, DateTime endTime, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the download link for transaction history by download id
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-futures-transaction-history-download-link-by-id" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/income/asyn/id
        /// </para>
        /// </summary>
        /// <param name="downloadId">["<c>downloadId</c>"] The download id as requested by <see cref="GetDownloadIdForTransactionHistoryAsync" /></param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download link information</returns>
        Task<HttpResult<BinanceFuturesDownloadLink>> GetDownloadLinkForTransactionHistoryAsync(string downloadId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets download id for downloading order history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-download-id-for-futures-order-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/order/asyn
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Start time of the data to download</param>
        /// <param name="endTime">["<c>endTime</c>"] End time of the data to download</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download id information</returns>
        Task<HttpResult<BinanceFuturesDownloadIdInfo>> GetDownloadIdForOrderHistoryAsync(DateTime startTime, DateTime endTime, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the download link for order history by download id
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-futures-order-history-download-link-by-id" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/order/asyn/id
        /// </para>
        /// </summary>
        /// <param name="downloadId">["<c>downloadId</c>"] The download id as requested by <see cref="GetDownloadIdForOrderHistoryAsync" /></param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download link information</returns>
        Task<HttpResult<BinanceFuturesDownloadLink>> GetDownloadLinkForOrderHistoryAsync(string downloadId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets download id for downloading trade history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-download-id-for-futures-trade-history" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/trade/asyn
        /// </para>
        /// </summary>
        /// <param name="startTime">["<c>startTime</c>"] Start time of the data to download</param>
        /// <param name="endTime">["<c>endTime</c>"] End time of the data to download</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download id information</returns>
        Task<HttpResult<BinanceFuturesDownloadIdInfo>> GetDownloadIdForTradeHistoryAsync(DateTime startTime, DateTime endTime, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the download link for trade history by download id
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-futures-trade-download-link-by-id" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/trade/asyn/id
        /// </para>
        /// </summary>
        /// <param name="downloadId">["<c>downloadId</c>"] The download id as requested by <see cref="GetDownloadIdForTradeHistoryAsync" /></param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Download link information</returns>
        Task<HttpResult<BinanceFuturesDownloadLink>> GetDownloadLinkForTradeHistoryAsync(string downloadId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets the order rate limits
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#query-user-rate-limit" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/rateLimit/order
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Order rate limits</returns>
        Task<HttpResult<BinanceRateLimit[]>> GetOrderRateLimitAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets BNB burn fee discount status
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#get-bnb-burn-status" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/feeBurn
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>BNB burn fee discount status</returns>
        Task<HttpResult<BinanceFuturesBnbBurnStatus>> GetBnbBurnStatusAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Sets BNB burn fee discount status
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#toggle-bnb-burn-on-futures-trade" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/feeBurn
        /// </para>
        /// </summary>
        /// <param name="feeBurn">["<c>feeBurn</c>"] Fee burn status</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>A successful response</returns>
        Task<HttpResult> SetBnbBurnStatusAsync(bool feeBurn, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets user symbol configuration
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#symbol-configuration" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/symbolConfig
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Symbol configuration</returns>
        Task<HttpResult<BinanceSymbolConfiguration[]>> GetSymbolConfigurationAsync(string? symbol = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets user account configuration
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/account#futures-account-configuration" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/accountConfig
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Account configuration</returns>
        Task<HttpResult<BinanceFuturesAccountConfiguration>> GetAccountConfigurationAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Signs the TradFi agreement
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-usd-s-m-futures/api/rest-api/trade#futures-tradfi-perps-contract" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/stock/contract
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>A successful response</returns>
        Task<HttpResult> SignTradFiAgreementAsync(long? receiveWindow = null, CancellationToken ct = default);
    }
}

