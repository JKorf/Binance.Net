using Binance.Net.Clients.SpotApi;
using Binance.Net.Enums;
using Binance.Net.Interfaces;
using Binance.Net.Interfaces.Clients.UsdFuturesApi;
using Binance.Net.Objects.Models.Futures;
using CryptoExchange.Net.Caching;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using System.Collections.Concurrent;

namespace Binance.Net.Clients.UsdFuturesApi
{
    internal partial class BinanceRestClientUsdFuturesSharedApi
    {
        #region Place Futures Trigger Order

        public PlaceFuturesTriggerOrderOptions PlaceFuturesTriggerOrderOptions { get; } = new PlaceFuturesTriggerOrderOptions(_exchangeName, false)
        {
            ParameterRuleOverrides = [
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.Required(x => x.PositionMode),
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.Leverage),
                RequestParameterRuleOverride<PlaceFuturesTriggerOrderRequest>.NotSupported(x => x.MarginMode),
            ]
        };
        async Task<IExchangeCallResult<SharedId>> IPlaceFuturesTriggerOrder.PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
            => await PlaceFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> PlaceFuturesTriggerOrderAsync(PlaceFuturesTriggerOrderRequest request, CancellationToken ct)
        {
            var validationError = PlaceFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            var side = GetTriggerOrderSide(request);
            var type = GetTriggerOrderParameters(request.PriceDirection, request.OrderPrice, side);

            var result = await _api.Trading.PlaceConditionalOrderAsync(
                request.Symbol!.GetSymbol(FormatSymbol),
                side,
                type,
                request.Quantity.QuantityInBaseAsset ?? request.Quantity.QuantityInContracts,
                timeInForce: request.OrderPrice == null ? null : TimeInForce.GoodTillCanceled,
                price: request.OrderPrice,
                triggerPrice: request.TriggerPrice,
                clientOrderId: request.ClientOrderId,
                positionSide: request.PositionMode == SharedPositionMode.OneWay ? null : request.PositionSide == SharedPositionSide.Long ? PositionSide.Long : PositionSide.Short,
                workingType: GetWorkingType(request),
                reduceOnly: request.ReduceOnly,
                ct: ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<SharedId>(result);

            // Return
            return HttpResult.Ok(result, new SharedId(result.Data.Id.ToString()));

        }

        #endregion

        private WorkingType? GetWorkingType(PlaceFuturesTriggerOrderRequest request)
        {
            if (request.TriggerPriceType == null)
                return null;

            if (request.TriggerPriceType == SharedTriggerPriceType.LastPrice)
                return WorkingType.Contract;

            if (request.TriggerPriceType == SharedTriggerPriceType.MarkPrice)
                return WorkingType.Mark;

            return WorkingType.Contract;
        }

        #region Get Futures Trigger Order

        public GetFuturesTriggerOrderOptions GetFuturesTriggerOrderOptions { get; } = new GetFuturesTriggerOrderOptions(_exchangeName, true);
        async Task<IExchangeCallResult<SharedFuturesTriggerOrder>> IGetFuturesTriggerOrder.GetFuturesTriggerOrderAsync(GetOrderRequest request, CancellationToken ct)
            => await GetFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedFuturesTriggerOrder>> GetFuturesTriggerOrderAsync(GetOrderRequest request, CancellationToken ct)
        {
            var validationError = GetFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedFuturesTriggerOrder>(Exchange, validationError);

            if (!long.TryParse(request.OrderId, out var id))
                throw new ArgumentException($"Invalid order id");

            var order = await _api.Trading.GetConditionalOrderAsync(
                id,
                ct: ct).ConfigureAwait(false);
            if (!order.Success)
                return HttpResult.Fail<SharedFuturesTriggerOrder>(order);

            var (orderType, orderDirection) = ParseTriggerDirections(order.Data.Type, order.Data.Side, order.Data.PositionSide, order.Data.ReduceOnly || order.Data.ClosePosition);
            // Return
            return HttpResult.Ok(order, new SharedFuturesTriggerOrder(
                ExchangeSymbolCache.ParseSymbol(_topicId, _api.EnvironmentName, null, order.Data.Symbol),
                order.Data.Symbol,
                order.Data.Id.ToString(),
                orderType,
                orderDirection,
                ParseTriggerStatus(order.Data.Status, order.Data.Quantity, order.Data.ActualQuantity),
                order.Data.TriggerPrice ?? 0,
                order.Data.PositionSide == PositionSide.Both ? null : order.Data.PositionSide == PositionSide.Long ? SharedPositionSide.Long : SharedPositionSide.Short,
                order.Data.CreateTime
                )
            {
                AveragePrice = order.Data.ActualPrice == 0 ? null : order.Data.ActualPrice,
                OrderPrice = order.Data.Price == 0 ? null : order.Data.Price,
                OrderQuantity = new SharedOrderQuantity(order.Data.Quantity, contractQuantity: order.Data.Quantity),
                QuantityFilled = order.Data.ActualQuantity == null ? null : new SharedOrderQuantity(order.Data.ActualQuantity, contractQuantity: order.Data.ActualQuantity),
                TimeInForce = ParseTimeInForce(order.Data.TimeInForce),
                UpdateTime = order.Data.UpdateTime,
                PositionSide = order.Data.PositionSide == PositionSide.Both ? null : order.Data.PositionSide == PositionSide.Long ? SharedPositionSide.Long : SharedPositionSide.Short,
                PlacedOrderId = order.Data.ActualOrderId?.ToString(),
                ClientOrderId = order.Data.ClientOrderId
            });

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

        #region Cancel Futures Trigger Order

        public CancelFuturesTriggerOrderOptions CancelFuturesTriggerOrderOptions { get; } = new CancelFuturesTriggerOrderOptions(_exchangeName, true);
        async Task<IExchangeCallResult<SharedId>> ICancelFuturesTriggerOrder.CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
            => await CancelFuturesTriggerOrderAsync(request, ct).ConfigureAwait(false);

        public async Task<HttpResult<SharedId>> CancelFuturesTriggerOrderAsync(CancelOrderRequest request, CancellationToken ct)
        {
            var validationError = CancelFuturesTriggerOrderOptions.ValidateRequest(request, this);
            if (validationError != null)
                return HttpResult.Fail<SharedId>(Exchange, validationError);

            if (!long.TryParse(request.OrderId, out var orderId))
                return HttpResult.Fail<SharedId>(Exchange, ArgumentError.Invalid(nameof(CancelOrderRequest.OrderId), "Invalid order id"));

            var order = await _api.Trading.CancelConditionalOrderAsync(orderId, ct: ct).ConfigureAwait(false);
            if (!order.Success)
                return HttpResult.Fail<SharedId>(order);

            return HttpResult.Ok(order, new SharedId(order.Data.Id.ToString()));

        }

        #endregion

        private OrderSide GetTriggerOrderSide(PlaceFuturesTriggerOrderRequest request)
        {
            if (request.PositionSide == SharedPositionSide.Long)
                return request.OrderDirection == SharedTriggerOrderDirection.Enter ? OrderSide.Buy : OrderSide.Sell;

            return request.OrderDirection == SharedTriggerOrderDirection.Enter ? OrderSide.Sell : OrderSide.Buy;
        }

        private ConditionalOrderType GetTriggerOrderParameters(SharedTriggerPriceDirection orderType, decimal? orderPrice, OrderSide side)
        {
            if (orderType == SharedTriggerPriceDirection.PriceBelow)
            {
                if (side == OrderSide.Buy)
                    // PriceBelow + Buy = TakeProfit order
                    return orderPrice == null ? ConditionalOrderType.TakeProfitMarket : ConditionalOrderType.TakeProfit;
                else
                    // PriceBelow + Sell = StopLoss order
                    return orderPrice == null ? ConditionalOrderType.StopMarket : ConditionalOrderType.Stop;
            }

            if (side == OrderSide.Buy)
                // PriceAbove + Buy = StopLoss order
                return orderPrice == null ? ConditionalOrderType.StopMarket : ConditionalOrderType.Stop;
            else
                // PriceAbove + Sell = TakeProfit order
                return orderPrice == null ? ConditionalOrderType.TakeProfitMarket : ConditionalOrderType.TakeProfit;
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
