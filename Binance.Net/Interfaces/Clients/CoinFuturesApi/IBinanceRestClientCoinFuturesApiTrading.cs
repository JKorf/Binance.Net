using Binance.Net.Enums;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Futures;
using Binance.Net.Objects.Models.Futures.AlgoOrders;

namespace Binance.Net.Interfaces.Clients.CoinFuturesApi
{
    /// <summary>
    /// Binance COIN-M futures trading endpoints, placing and managing orders.
    /// </summary>
    public interface IBinanceRestClientCoinFuturesApiTrading
    {
        /// <summary>
        /// Places a new order
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#new-order" /><br />
        /// Endpoint:<br />
        /// POST /dapi/v1/order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="side">["<c>side</c>"] The order side (buy/sell)</param>
        /// <param name="type">["<c>type</c>"] The order type</param>
        /// <param name="timeInForce">["<c>timeInForce</c>"] Lifetime of the order (GoodTillCancel/ImmediateOrCancel/FillOrKill)</param>
        /// <param name="quantity">["<c>quantity</c>"] The quantity of the base symbol</param>
        /// <param name="positionSide">["<c>positionSide</c>"] The position side</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Specify as true if the order is intended to only reduce the position</param>
        /// <param name="price">["<c>price</c>"] The price to use</param>
        /// <param name="newClientOrderId">["<c>newClientOrderId</c>"] Unique id for order</param>
        /// <param name="stopPrice">["<c>stopPrice</c>"] Used for stop orders</param>
        /// <param name="activationPrice">["<c>activationPrice</c>"] Used with TRAILING_STOP_MARKET orders, default as the latest price(supporting different workingType)</param>
        /// <param name="callbackRate">["<c>callbackRate</c>"] Used with TRAILING_STOP_MARKET orders</param>
        /// <param name="workingType">["<c>workingType</c>"] stopPrice triggered by: "MARK_PRICE", "CONTRACT_PRICE"</param>
        /// <param name="closePosition">["<c>closePosition</c>"] Close-All,used with STOP_MARKET or TAKE_PROFIT_MARKET.</param>
        /// <param name="orderResponseType">["<c>newOrderRespType</c>"] The response type. Default Acknowledge</param>
        /// <param name="priceProtect">["<c>priceProtect</c>"] If true when price reaches stopPrice, difference between "MARK_PRICE" and "CONTRACT_PRICE" cannot be larger than "triggerProtect" of the symbol.</param>
        /// <param name="priceMatch">["<c>priceMatch</c>"] Only available for Limit/Stop/TakeProfit order</param>
        /// <param name="selfTradePreventionMode">["<c>selfTradePreventionMode</c>"] Self trade prevention mode</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Details of the placed order</returns>
        Task<HttpResult<BinanceFuturesOrder>> PlaceOrderAsync(
            string symbol,
            OrderSide side,
            FuturesOrderType type,
            decimal? quantity,
            decimal? price = null,
            PositionSide? positionSide = null,
            TimeInForce? timeInForce = null,
            bool? reduceOnly = null,
            string? newClientOrderId = null,
            decimal? stopPrice = null,
            decimal? activationPrice = null,
            decimal? callbackRate = null,
            WorkingType? workingType = null,
            bool? closePosition = null,
            OrderResponseType? orderResponseType = null,
            bool? priceProtect = null,
            PriceMatch? priceMatch = null,
            SelfTradePreventionMode? selfTradePreventionMode = null,
            int? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Places multiple orders in one call
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#place-multiple-orders" /><br />
        /// Endpoint:<br />
        /// POST /dapi/v1/batchOrders
        /// </para>
        /// </summary>
        /// <param name="orders">["<c>batchOrders</c>"] The orders to place</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Returns a list of call results, one for each order. The order the results are in is the order the orders were sent</returns>
        Task<HttpResult<CallResult<BinanceFuturesOrder>[]>> PlaceMultipleOrdersAsync(
            IEnumerable<BinanceFuturesBatchOrder> orders,
            int? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Retrieves data for a specific order. Either orderId or origClientOrderId should be provided.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#query-order" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="orderId">["<c>orderId</c>"] The order id of the order</param>
        /// <param name="origClientOrderId">["<c>origClientOrderId</c>"] The client order id of the order</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The specific order</returns>
        Task<HttpResult<BinanceFuturesOrder>> GetOrderAsync(string symbol, long? orderId = null, string? origClientOrderId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Cancels a pending order
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#cancel-order" /><br />
        /// Endpoint:<br />
        /// DELETE /dapi/v1/order
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="orderId">["<c>orderId</c>"] The order id of the order</param>
        /// <param name="origClientOrderId">["<c>origClientOrderId</c>"] The client order id of the order</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Details of the canceled order</returns>
        Task<HttpResult<BinanceFuturesOrder>> CancelOrderAsync(string symbol, long? orderId = null, string? origClientOrderId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Cancels all open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#cancel-all-open-orders" /><br />
        /// Endpoint:<br />
        /// DELETE /dapi/v1/allOpenOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Result of canceling all open orders</returns>
        Task<HttpResult<BinanceFuturesCancelAllOrders>> CancelAllOrdersAsync(string symbol, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Cancels all open orders of the specified symbol at the end of the specified countdown. This REST endpoint helps ensure your open orders are canceled in case of an outage. The endpoint should be called repeatedly as heartbeat
        /// so that the existing countdown time can be canceled and replaced by a new one.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#auto-cancel-all-open-orders" /><br />
        /// Endpoint:<br />
        /// POST /dapi/v1/countdownCancelAll
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `BTCUSD_PERP`</param>
        /// <param name="countDownTime">["<c>countdownTime</c>"] The time after which all open orders should cancel, or 0 to cancel an existing timer</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Countdown result</returns>
        Task<HttpResult<BinanceFuturesCountDownResult>> CancelAllOrdersAfterTimeoutAsync(string symbol, TimeSpan countDownTime, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Cancels multiple orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#cancel-multiple-orders" /><br />
        /// Endpoint:<br />
        /// DELETE /dapi/v1/batchOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="orderIdList">["<c>orderIdList</c>"] The list of order ids to cancel</param>
        /// <param name="origClientOrderIdList">["<c>origClientOrderIdList</c>"] The list of client order ids to cancel</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Results of canceling each order</returns>
        Task<HttpResult<CallResult<BinanceFuturesOrder>[]>> CancelMultipleOrdersAsync(string symbol, IEnumerable<long>? orderIdList = null, IEnumerable<string>? origClientOrderIdList = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Retrieves data for a specific open order. Either orderId or origClientOrderId should be provided.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#query-current-open-order" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/openOrder
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `BTCUSD_PERP`</param>
        /// <param name="orderId">["<c>orderId</c>"] The order id of the order</param>
        /// <param name="origClientOrderId">["<c>origClientOrderId</c>"] The client order id of the order</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>The specific order</returns>
        Task<HttpResult<BinanceFuturesOrder>> GetOpenOrderAsync(string symbol, long? orderId = null, string? origClientOrderId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets a list of open orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#current-all-open-orders" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/openOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get open orders for, for example `BTCUSD_PERP`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of open orders</returns>
        Task<HttpResult<BinanceFuturesOrder[]>> GetOpenOrdersAsync(string? symbol = null, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets all orders for the provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#all-orders" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/allOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get orders for, for example `BTCUSD_PERP`</param>
        /// <param name="orderId">["<c>orderId</c>"] If set, only orders with an order id higher than the provided will be returned</param>
        /// <param name="startTime">["<c>startTime</c>"] If set, only orders placed after this time will be returned</param>
        /// <param name="endTime">["<c>endTime</c>"] If set, only orders placed before this time will be returned</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of orders</returns>
        Task<HttpResult<BinanceFuturesOrder[]>> GetOrdersAsync(string? symbol = null, long? orderId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets a list of users forced orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#users-force-orders" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/forceOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol to get forced orders for, for example `BTCUSD_PERP`</param>
        /// <param name="closeType">["<c>autoCloseType</c>"] Filter by reason for close</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of forced orders</returns>
        Task<HttpResult<BinanceFuturesOrder[]>> GetForcedOrdersAsync(string? symbol = null,
            AutoCloseType? closeType = null, DateTime? startTime = null, DateTime? endTime = null,
            int? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets all user trades for provided symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#account-trade-list" /><br />
        /// Endpoint:<br />
        /// GET /dapi/v1/userTrades
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to get trades for, for example `BTCUSD_PERP`</param>
        /// <param name="pair">["<c>pair</c>"] Symbol to get trades for, for example `BTCUSD`</param>
        /// <param name="limit">["<c>limit</c>"] The max number of results</param>
        /// <param name="fromId">["<c>fromId</c>"] TradeId to fetch from. Default gets most recent trades</param>
        /// <param name="orderId">["<c>orderId</c>"] Get the trades for a specific order</param>
        /// <param name="startTime">["<c>startTime</c>"] Orders newer than this date will be retrieved</param>
        /// <param name="endTime">["<c>endTime</c>"] Orders older than this date will be retrieved</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of trades</returns>
        Task<HttpResult<BinanceFuturesCoinTrade[]>> GetUserTradesAsync(string? symbol = null, string? pair = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, long? fromId = null, long? orderId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Places a new conditional order
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#new-algo-order" /><br />
        /// Endpoint:<br />
        /// POST /fapi/v1/algoOrder
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol the order is for, for example `ETHUSDT`</param>
        /// <param name="side">["<c>side</c>"] The order side (buy/sell)</param>
        /// <param name="type">["<c>type</c>"] The order type</param>
        /// <param name="timeInForce">["<c>timeInForce</c>"] Lifetime of the order (GoodTillCancel/ImmediateOrCancel/FillOrKill)</param>
        /// <param name="quantity">["<c>quantity</c>"] The quantity of the base symbol</param>
        /// <param name="positionSide">["<c>positionSide</c>"] The position side</param>
        /// <param name="reduceOnly">["<c>reduceOnly</c>"] Specify as true if the order is intended to only reduce the position</param>
        /// <param name="price">["<c>price</c>"] The price to use</param>
        /// <param name="clientOrderId">["<c>clientAlgoId</c>"] Unique id for order</param>
        /// <param name="triggerPrice">["<c>triggerPrice</c>"] Trigger price</param>
        /// <param name="activationPrice">["<c>activatePrice</c>"] Used with TRAILING_STOP_MARKET orders, default as the latest price(supporting different workingType)</param>
        /// <param name="callbackRate">["<c>callbackRate</c>"] Used with TRAILING_STOP_MARKET orders</param>
        /// <param name="workingType">["<c>workingType</c>"] stopPrice triggered by: "MARK_PRICE", "CONTRACT_PRICE"</param>
        /// <param name="closePosition">["<c>closePosition</c>"] Close-All,used with STOP_MARKET or TAKE_PROFIT_MARKET.</param>
        /// <param name="priceProtect">["<c>priceProtect</c>"] If true when price reaches stopPrice, difference between "MARK_PRICE" and "CONTRACT_PRICE" cannot be larger than "triggerProtect" of the symbol.</param>
        /// <param name="priceMatch">["<c>priceMatch</c>"] Only available for Limit/Stop/TakeProfit order</param>
        /// <param name="selfTradePreventionMode">["<c>selfTradePreventionMode</c>"] Self trade prevention mode</param>
        /// <param name="goodTillDate">["<c>goodTillDate</c>"] Order cancel time for timeInForce GoodTillDate</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Placed conditional order details</returns>
        Task<HttpResult<BinanceFuturesConditionalOrder>> PlaceConditionalOrderAsync(
            string symbol,
            Enums.OrderSide side,
            ConditionalOrderType type,
            decimal? quantity,
            decimal? price = null,
            Enums.PositionSide? positionSide = null,
            TimeInForce? timeInForce = null,
            bool? reduceOnly = null,
            string? clientOrderId = null,
            decimal? triggerPrice = null,
            decimal? activationPrice = null,
            decimal? callbackRate = null,
            WorkingType? workingType = null,
            bool? closePosition = null,
            bool? priceProtect = null,
            PriceMatch? priceMatch = null,
            SelfTradePreventionMode? selfTradePreventionMode = null,
            DateTime? goodTillDate = null,
            int? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancels an active conditional order
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#cancel-algo-order" /><br />
        /// Endpoint:<br />
        /// DELETE /fapi/v1/algoOrder
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>algoId</c>"] Id of the order to cancel. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientAlgoId</c>"] Client order id of the order to cancel. Either this or orderId should be provided</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Canceled conditional order details</returns>
        Task<HttpResult<BinanceAlgoResult>> CancelConditionalOrderAsync(
            long? orderId = null,
            string? clientOrderId = null,
            long? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancels all open conditional orders on a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#cancel-all-algo-open-orders" /><br />
        /// Endpoint:<br />
        /// DELETE /fapi/v1/algoOpenOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Symbol to close conditional orders on, for example `ETHUSDT`</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Whether the request was successful</returns>
        Task<HttpResult<BinanceResult>> CancelAllConditionalOrdersAsync(
            string symbol,
            long? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets all open conditional orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#current-all-algo-open-orders" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/openAlgoOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `ETHUSDT`</param>
        /// <param name="algoType">["<c>algoType</c>"] Filter by algo type</param>
        /// <param name="orderId">["<c>orderId</c>"] Filter by order id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Open conditional orders</returns>
        Task<HttpResult<BinanceFuturesConditionalOrder[]>> GetOpenConditionalOrdersAsync(
            string? symbol = null,
            string? algoType = null,
            long? orderId = null,
            long? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets info on a specific conditional order
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#query-algo-order" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/algoOrder
        /// </para>
        /// </summary>
        /// <param name="orderId">["<c>algoId</c>"] Id of the order to retrieve. Either this or clientOrderId should be provided</param>
        /// <param name="clientOrderId">["<c>clientAlgoId</c>"] Client order id of the order to retrieve. Either this or orderId should be provided</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Conditional order details</returns>
        Task<HttpResult<BinanceFuturesConditionalOrder>> GetConditionalOrderAsync(
            long? orderId = null,
            string? clientOrderId = null,
            long? receiveWindow = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets all conditional orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/core-trading-derivatives-trading-coin-m-futures/api/rest-api/trade#query-all-algo-orders" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/allAlgoOrders
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="orderId">["<c>orderId</c>"] Order id</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="limit">["<c>limit</c>"] Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Conditional orders</returns>
        Task<HttpResult<BinanceFuturesConditionalOrder[]>> GetConditionalOrdersAsync(
            string symbol,
            long? orderId = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? page = null,
            int? limit = null,
            long? receiveWindow = null,
            CancellationToken ct = default);
    }
}

