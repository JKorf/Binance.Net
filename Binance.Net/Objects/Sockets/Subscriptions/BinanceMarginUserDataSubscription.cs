using Binance.Net.Clients.SpotApi;
using Binance.Net.Objects.Internal;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Spot.Margin;
using Binance.Net.Objects.Models.Spot.Socket;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Binance.Net.Objects.Sockets.Subscriptions
{
    /// <summary>
    /// Margin user data stream (v2) subscription. Carries the cross and isolated margin order, account position and balance
    /// updates, and for cross margin the margin level and liability changes.
    /// </summary>
    internal class BinanceMarginUserDataSubscription : Subscription
    {
        private readonly BinanceSocketClientSpotApi _client;
        private readonly string? _listenKey;

        private readonly Action<DataEvent<BinanceStreamOrderUpdate>>? _orderHandler;
        private readonly Action<DataEvent<BinanceStreamOrderList>>? _orderListHandler;
        private readonly Action<DataEvent<BinanceStreamPositionsUpdate>>? _positionHandler;
        private readonly Action<DataEvent<BinanceStreamBalanceUpdate>>? _balanceHandler;
        private readonly Action<DataEvent<BinanceStreamEvent>>? _streamTerminatedHandler;
        private readonly Action<DataEvent<BinanceMarginCallUpdate>>? _marginLevelHandler;
        private readonly Action<DataEvent<BinanceLiabilityUpdate>>? _liabilityHandler;

        public BinanceMarginUserDataSubscription(
            ILogger logger,
            BinanceSocketClientSpotApi client,
            string? listenKey,
            Action<DataEvent<BinanceStreamOrderUpdate>>? orderHandler,
            Action<DataEvent<BinanceStreamOrderList>>? orderListHandler,
            Action<DataEvent<BinanceStreamPositionsUpdate>>? positionHandler,
            Action<DataEvent<BinanceStreamBalanceUpdate>>? balanceHandler,
            Action<DataEvent<BinanceStreamEvent>>? streamTerminatedHandler,
            Action<DataEvent<BinanceMarginCallUpdate>>? marginLevelHandler,
            Action<DataEvent<BinanceLiabilityUpdate>>? liabilityHandler) : base(logger, false)
        {
            _client = client;
            _listenKey = listenKey;
            _orderHandler = orderHandler;
            _orderListHandler = orderListHandler;
            _positionHandler = positionHandler;
            _balanceHandler = balanceHandler;
            _streamTerminatedHandler = streamTerminatedHandler;
            _marginLevelHandler = marginLevelHandler;
            _liabilityHandler = liabilityHandler;

            MessageRouter = MessageRouter.Create([
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamPositionsUpdate>>("outboundAccountPosition", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamBalanceUpdate>>("balanceUpdate", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamOrderUpdate>>("executionReport", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamOrderList>>("listStatus", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamEvent>>("eventStreamTerminated", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceStreamEvent>>("listenKeyExpired", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceMarginCallUpdate>>("marginLevelChange", DoHandleMessage),
                MessageRoute.CreateForEvent<BinanceCombinedStream<BinanceLiabilityUpdate>>("liabilityChange", DoHandleMessage),
            ]);
        }

        protected override Query? GetSubQuery(SocketConnection connection)
        {
            return new BinanceSystemQuery<BinanceSocketQueryResponse>(new BinanceSocketRequest
            {
                Method = "SUBSCRIBE",
                Params = [_listenKey ?? TokenLease!.Token.Token],
                Id = ExchangeHelpers.NextId()
            }, false);
        }

        protected override Query? GetUnsubQuery(SocketConnection connection)
        {
            return new BinanceSystemQuery<BinanceSocketQueryResponse>(new BinanceSocketRequest
            {
                Method = "UNSUBSCRIBE",
                Params = [_listenKey ?? TokenLease!.Token.Token],
                Id = ExchangeHelpers.NextId()
            }, false);
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceStreamPositionsUpdate> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);
            _positionHandler?.Invoke(
                new DataEvent<BinanceStreamPositionsUpdate>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceStreamBalanceUpdate> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);
            _balanceHandler?.Invoke(
                new DataEvent<BinanceStreamBalanceUpdate>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceStreamOrderUpdate> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);
            _orderHandler?.Invoke(
                new DataEvent<BinanceStreamOrderUpdate>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithSymbol(message.Data.Symbol)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceStreamOrderList> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);
            _orderListHandler?.Invoke(
                new DataEvent<BinanceStreamOrderList>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithSymbol(message.Data.Symbol)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceStreamEvent> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);
            _streamTerminatedHandler?.Invoke(
                new DataEvent<BinanceStreamEvent>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceMarginCallUpdate> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);

            message.Data.ListenKey = message.Stream;
            _marginLevelHandler?.Invoke(
                new DataEvent<BinanceMarginCallUpdate>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }

        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, BinanceCombinedStream<BinanceLiabilityUpdate> message)
        {
            _client.UpdateTimeOffset(message.Data.EventTime);

            message.Data.ListenKey = message.Stream;
            _liabilityHandler?.Invoke(
                new DataEvent<BinanceLiabilityUpdate>(BinanceExchange.ExchangeName, message.Data, receiveTime, originalData)
                    .WithUpdateType(SocketUpdateType.Update)
                    .WithStreamId(message.Stream)
                    .WithDataTimestamp(message.Data.EventTime, _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }
    }
}