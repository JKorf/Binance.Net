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
        /// Subscribes to the margin user data stream (v2), which carries the cross and isolated margin order, account position
        /// and balance updates, and for cross margin the margin level and liability changes. The listen key is internally
        /// managed and kept alive.
        /// <para><a href="https://developers.binance.com/docs/margin_trading/risk-data-stream" /></para>
        /// </summary>
        /// <param name="onOrderUpdateMessage">The event handler for whenever an order status update is received</param>
        /// <param name="onOcoOrderUpdateMessage">The event handler for whenever an OCO order status update is received</param>
        /// <param name="onAccountPositionMessage">The event handler for whenever an account position update is received</param>
        /// <param name="onAccountBalanceUpdate">The event handler for whenever a deposit or withdrawal has been processed and the account balance has changed</param>
        /// <param name="onUserDataStreamTerminated">The event handler for when the User Data Stream is stopped or its listen key expired</param>
        /// <param name="onMarginLevelChange">The event handler for whenever the margin level changes. Cross margin only</param>
        /// <param name="onLiabilityChange">The event handler for whenever a liability changes (borrow, repay, interest, debt change). Cross margin only</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUserDataUpdatesAsync(
            Action<DataEvent<BinanceStreamOrderUpdate>>? onOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamOrderList>>? onOcoOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamPositionsUpdate>>? onAccountPositionMessage = null,
            Action<DataEvent<BinanceStreamBalanceUpdate>>? onAccountBalanceUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onUserDataStreamTerminated = null,
            Action<DataEvent<BinanceMarginCallUpdate>>? onMarginLevelChange = null,
            Action<DataEvent<BinanceLiabilityUpdate>>? onLiabilityChange = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribes to the margin user data stream (v2) using a listen key. The caller keeps the listen key alive with
        /// <see cref="IBinanceRestClientSpotApiAccount.KeepAliveMarginUserDataStreamAsync(CancellationToken)">KeepAliveMarginUserDataStreamAsync</see>
        /// and closes it with <see cref="IBinanceRestClientSpotApiAccount.StopMarginUserDataStreamAsync(CancellationToken)">StopMarginUserDataStreamAsync</see>.
        /// <para><a href="https://developers.binance.com/docs/margin_trading/risk-data-stream" /></para>
        /// </summary>
        /// <param name="listenKey">The listen key obtained from <see cref="IBinanceRestClientSpotApiAccount.StartMarginUserDataStreamAsync(CancellationToken)">StartMarginUserDataStreamAsync</see></param>
        /// <param name="onOrderUpdateMessage">The event handler for whenever an order status update is received</param>
        /// <param name="onOcoOrderUpdateMessage">The event handler for whenever an OCO order status update is received</param>
        /// <param name="onAccountPositionMessage">The event handler for whenever an account position update is received</param>
        /// <param name="onAccountBalanceUpdate">The event handler for whenever a deposit or withdrawal has been processed and the account balance has changed</param>
        /// <param name="onUserDataStreamTerminated">The event handler for when the User Data Stream is stopped or its listen key expired</param>
        /// <param name="onMarginLevelChange">The event handler for whenever the margin level changes. Cross margin only</param>
        /// <param name="onLiabilityChange">The event handler for whenever a liability changes (borrow, repay, interest, debt change). Cross margin only</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToMarginUserDataUpdatesAsync(
            string listenKey,
            Action<DataEvent<BinanceStreamOrderUpdate>>? onOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamOrderList>>? onOcoOrderUpdateMessage = null,
            Action<DataEvent<BinanceStreamPositionsUpdate>>? onAccountPositionMessage = null,
            Action<DataEvent<BinanceStreamBalanceUpdate>>? onAccountBalanceUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onUserDataStreamTerminated = null,
            Action<DataEvent<BinanceMarginCallUpdate>>? onMarginLevelChange = null,
            Action<DataEvent<BinanceLiabilityUpdate>>? onLiabilityChange = null,
            CancellationToken ct = default);
    }
}