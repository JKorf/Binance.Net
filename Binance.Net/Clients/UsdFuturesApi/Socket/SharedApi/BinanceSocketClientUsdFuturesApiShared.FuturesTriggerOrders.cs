using Binance.Net.Enums;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;

namespace Binance.Net.Clients.UsdFuturesApi
{
    internal partial class BinanceSocketClientUsdFuturesSharedApi
    {
        #region Subscribe To Futures Trigger Order Updates

        public SubscribeFuturesTriggerOrderOptions SubscribeFuturesTriggerOrderOptions { get; }
            = new SubscribeFuturesTriggerOrderOptions(_exchangeName, true);
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToFuturesTriggerOrderUpdatesAsync(SubscribeFuturesTriggerOrderRequest request, Action<DataEvent<SharedFuturesTriggerOrder[]>> handler, CancellationToken ct)
        {
            var validationError = SubscribeFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError);

            var result = await _api.Account.SubscribeToUserDataUpdatesAsync(
                onAlgoOrderUpdate: update =>
                {
                    var order = update.Data.Order;
                    var (orderType, orderDirection) = ParseTriggerDirections(order.Type, order.Side, order.PositionSide, order.ReduceOnly || order.ClosePosition);
                    handler(update.ToType(new[] {
                        new SharedFuturesTriggerOrder(
                            ExchangeSymbolCache.ParseSymbol(_topicId, _api.EnvironmentName, null, order.Symbol), order.Symbol,
                            order.Id.ToString(),
                            orderType,
                            orderDirection,
                            ParseTriggerStatus(order.Status, order.Quantity, order.QuantityFilled),
                            order.TriggerPrice ?? 0,
                            order.PositionSide == PositionSide.Both ? null : order.PositionSide == PositionSide.Long ? SharedPositionSide.Long : SharedPositionSide.Short,
                            null)
                        {
                            AveragePrice = order.AverageFillPrice == 0 ? null : order.AverageFillPrice,
                            OrderPrice = order.Price == 0 ? null : order.Price,
                            OrderQuantity = new SharedOrderQuantity(order.Quantity, contractQuantity: order.Quantity),
                            QuantityFilled = order.QuantityFilled == null ? null : new SharedOrderQuantity(order.QuantityFilled, contractQuantity: order.QuantityFilled),
                            TimeInForce = order.TimeInForce == TimeInForce.ImmediateOrCancel ? SharedTimeInForce.ImmediateOrCancel : order.TimeInForce == TimeInForce.FillOrKill ? SharedTimeInForce.FillOrKill : SharedTimeInForce.GoodTillCanceled,
                            UpdateTime = update.Data.Timestamp,
                            PlacedOrderId = order.ActualOrderId?.ToString(),
                            ClientOrderId = order.ClientOrderId
                        }
                    }));
                },
                ct: ct).ConfigureAwait(false);

            return result;
        }

        #endregion

        private SharedTriggerOrderStatus ParseTriggerStatus(AlgoOrderStatus status, decimal quantity, decimal? quantityFilled)
        {
            // Finished means the placed order is done, which can also be a cancel or expire of a limit order
            if (status == AlgoOrderStatus.Finished)
                return quantityFilled > 0 && quantityFilled >= quantity ? SharedTriggerOrderStatus.Filled : SharedTriggerOrderStatus.CanceledOrRejected;

            if (status == AlgoOrderStatus.Triggered)
                return SharedTriggerOrderStatus.Triggered;

            if (status == AlgoOrderStatus.Canceled
                || status == AlgoOrderStatus.Rejected
                || status == AlgoOrderStatus.Expired)
            {
                return SharedTriggerOrderStatus.CanceledOrRejected;
            }

            if (status == AlgoOrderStatus.New
                || status == AlgoOrderStatus.Triggering)
            {
                return SharedTriggerOrderStatus.Active;
            }

            return SharedTriggerOrderStatus.Unknown;
        }

        private (SharedOrderType, SharedTriggerOrderDirection) ParseTriggerDirections(FuturesOrderType orderType, OrderSide side, PositionSide positionSide, bool closesPosition)
        {
            // One way orders have no position side, so assume a long
            var isEnter = !closesPosition && side == (positionSide == PositionSide.Short ? OrderSide.Sell : OrderSide.Buy);

            if (orderType == FuturesOrderType.TakeProfit || orderType == FuturesOrderType.TakeProfitMarket)
            {
                if (isEnter)
                {
                    return (
                        orderType == FuturesOrderType.TakeProfitMarket ? SharedOrderType.Market : SharedOrderType.Limit,
                        SharedTriggerOrderDirection.Enter);
                }
                else
                {
                    return (
                        orderType == FuturesOrderType.TakeProfitMarket ? SharedOrderType.Market : SharedOrderType.Limit,
                        SharedTriggerOrderDirection.Exit);
                }
            }

            if (isEnter)
            {
                return (
                    orderType == FuturesOrderType.StopMarket || orderType == FuturesOrderType.TrailingStopMarket ? SharedOrderType.Market : SharedOrderType.Limit,
                    SharedTriggerOrderDirection.Enter);
            }
            else
            {
                return (
                    orderType == FuturesOrderType.StopMarket || orderType == FuturesOrderType.TrailingStopMarket ? SharedOrderType.Market : SharedOrderType.Limit,
                    SharedTriggerOrderDirection.Exit);
            }
        }
    }
}
