using Binance.Net.Objects;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Spot;
using Binance.Net.Objects.Models.Spot.Margin;
using Binance.Net.Objects.Models.Spot.Socket;
using Binance.Net.Objects.Sockets.Subscriptions;
using CryptoExchange.Net.Objects.Sockets;

namespace Binance.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Binance Spot Account socket requests and subscriptions
    /// </summary>
    public interface IBinanceSocketClientSpotApiAccount
    {
        /// <summary>
        /// Gets account information, including balances
        /// <para><a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/ws-api/account#account-status" /></para>
        /// </summary>
        /// <param name="omitZeroBalances">When true only return non-zero balances in the account</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Account information response</returns>
        Task<QueryResult<BinanceResponse<BinanceAccountInfo>>> GetAccountInfoAsync(bool? omitZeroBalances = null, CancellationToken ct = default);

        /// <summary>
        /// Gets order rate limit status
        /// <para><a href="https://developers.binance.com/en/docs/catalog/core-trading-spot-trading/api/ws-api/account#account-rate-limits-orders" /></para>
        /// </summary>
        /// <param name="symbols">Filter by symbols, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Order rate limit status response</returns>
        Task<QueryResult<BinanceResponse<BinanceCurrentRateLimit[]>>> GetOrderRateLimitsAsync(IEnumerable<string>? symbols = null, CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the account update stream
        /// <para><a href="https://developers.binance.com/en/docs/products/spot/user-data-stream#user-data-stream-events" /></para>
        /// </summary>
        /// <param name="onOrderUpdateMessage">The event handler for whenever an order status update is received</param>
        /// <param name="onOcoOrderUpdateMessage">The event handler for whenever an OCO order status update is received</param>
        /// <param name="onAccountPositionMessage">The event handler for whenever an account position update is received. Account position updates are a list of changed funds</param>
        /// <param name="onAccountBalanceUpdate">The event handler for whenever a deposit or withdrawal has been processed and the account balance has changed</param>
        /// <param name="onUserDataStreamTerminated">The event handler for when the User Data Stream is stopped</param>
        /// <param name="onBalanceLockUpdate">The event handler for when the part of your spot wallet balance is locked/unlocked by an external system, for example when used as margin collateral.</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
                                                                             Action<DataEvent<BinanceStreamOrderUpdate>>? onOrderUpdateMessage = null,
                                                                             Action<DataEvent<BinanceStreamOrderList>>? onOcoOrderUpdateMessage = null,
                                                                             Action<DataEvent<BinanceStreamPositionsUpdate>>? onAccountPositionMessage = null,
                                                                             Action<DataEvent<BinanceStreamBalanceUpdate>>? onAccountBalanceUpdate = null,
                                                                             Action<DataEvent<BinanceStreamEvent>>? onUserDataStreamTerminated = null,
                                                                             Action<DataEvent<BinanceStreamBalanceLockUpdate>>? onBalanceLockUpdate = null,
                                                                             CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the cross margin account update stream, listen key is internally managed and automatically renewed
        /// <para><a href="https://developers.binance.com/en/docs/products/margin-trading/listen-token-data-stream#websocket-api-method--userdatastreamsubscribelistentoken" /></para>
        /// </summary>
        /// <param name="onOrderUpdateMessage">The event handler for whenever an order status update is received</param>
        /// <param name="onOcoOrderUpdateMessage">The event handler for whenever an OCO order status update is received</param>
        /// <param name="onAccountPositionMessage">The event handler for whenever an account position update is received</param>
        /// <param name="onAccountBalanceUpdate">The event handler for whenever a deposit or withdrawal has been processed and the account balance has changed</param>
        /// <param name="onUserDataStreamTerminated">The event handler for when the User Data Stream is stopped</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUserDataUpdatesAsync(
            Action<DataEvent<BinanceStreamOrderUpdate>>? onOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamOrderList>>? onOcoOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamPositionsUpdate>>? onAccountPositionMessage = null,
            Action<DataEvent<BinanceStreamBalanceUpdate>>? onAccountBalanceUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onUserDataStreamTerminated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the cross margin account update stream using a listen token
        /// <para><a href="https://developers.binance.com/en/docs/products/margin-trading/listen-token-data-stream#websocket-api-method--userdatastreamsubscribelistentoken" /></para>
        /// </summary>
        /// <param name="listenToken">The listen token obtained from <see cref="IBinanceRestClientSpotApiAccount.GetMarginUserListenTokenAsync(string?, TimeSpan?, CancellationToken)">GetMarginUserListenTokenAsync</see></param>
        /// <param name="onOrderUpdateMessage">The event handler for whenever an order status update is received</param>
        /// <param name="onOcoOrderUpdateMessage">The event handler for whenever an OCO order status update is received</param>
        /// <param name="onAccountPositionMessage">The event handler for whenever an account position update is received</param>
        /// <param name="onAccountBalanceUpdate">The event handler for whenever a deposit or withdrawal has been processed and the account balance has changed</param>
        /// <param name="onUserDataStreamTerminated">The event handler for when the User Data Stream is stopped</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUserDataUpdatesAsync(
            string listenToken,
            Action<DataEvent<BinanceStreamOrderUpdate>>? onOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamOrderList>>? onOcoOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamPositionsUpdate>>? onAccountPositionMessage = null,
            Action<DataEvent<BinanceStreamBalanceUpdate>>? onAccountBalanceUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onUserDataStreamTerminated = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the risk data account update stream. Listen key is automatically retrieved and kept alive.
        /// </summary>
        /// <param name="onMarginCallUpdate">Event handler for margin call status updates</param>
        /// <param name="onLiabilityUpdate">Event handler for liability updates</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserRiskDataUpdatesAsync(
            Action<DataEvent<BinanceMarginCallUpdate>>? onMarginCallUpdate = null,
            Action<DataEvent<BinanceLiabilityUpdate>>? onLiabilityUpdate = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the risk data account update stream. Before using this method, call <see cref="IBinanceRestClientSpotApiAccount.StartRiskDataUserStreamAsync(CancellationToken)">StartRiskDataUserStreamAsync</see> to start the stream and obtain a listen key.
        /// </summary>
        /// <param name="listenKey">Listen key retrieved by the <see cref="IBinanceRestClientSpotApiAccount.StartRiskDataUserStreamAsync(CancellationToken)">StartRiskDataUserStreamAsync</see> method</param>
        /// <param name="onMarginCallUpdate">Event handler for margin call status updates</param>
        /// <param name="onLiabilityUpdate">Event handler for liability updates</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserRiskDataUpdatesAsync(
            string listenKey,
            Action<DataEvent<BinanceMarginCallUpdate>>? onMarginCallUpdate = null,
            Action<DataEvent<BinanceLiabilityUpdate>>? onLiabilityUpdate = null,
            CancellationToken ct = default);

        /// <summary>
        /// Seamlessly renews the margin user data stream listen token on the existing connection without disconnecting. Call every ~12 hours before expiry.
        /// <para><a href="https://developers.binance.com/en/docs/products/margin-trading/listen-token-data-stream#websocket-api-method--userdatastreamsubscribelistentoken" /></para>
        /// </summary>
        /// <param name="newListenToken">Listen token retrieved by the <see cref="IBinanceRestClientSpotApiAccount.GetMarginUserListenTokenAsync(string?, TimeSpan?, CancellationToken)">GetMarginUserListenTokenAsync</see> method</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A successful response</returns>
        Task<CallResult> UpdateMarginUserDataTokenAsync(string newListenToken, CancellationToken ct = default);
    }
}