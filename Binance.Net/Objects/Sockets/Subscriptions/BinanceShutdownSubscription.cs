using Binance.Net.Objects.Models;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace Binance.Net.Objects.Sockets.Subscriptions
{
    /// <inheritdoc />
    internal class BinanceShutdownSubscription : SystemSubscription
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BinanceShutdownSubscription(ILogger logger) : base(logger)
        {
            MessageRouter = MessageRouter.CreateForEvent<BinanceCombinedStream<BinanceStreamEvent>>("!serverShutdown", (connection, _, _, _) => HandleShutdown(connection));
        }

        private CallResult HandleShutdown(SocketConnection connection)
        {
            _logger.LogInformation($"[Sckt {connection.SocketId}] Received server shutdown event, reconnecting");
            _ = connection.TriggerReconnectAsync();
            return CallResult.Ok();
        }
    }
}
