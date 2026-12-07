using Binance.Net.Interfaces.Clients;
using CryptoExchange.Net.OrderBook.V2;
using CryptoExchange.Net.OrderBook.V2.Interfaces;
using CryptoExchange.Net.SharedApis;

namespace Binance.Net.SymbolOrderBooks
{
    /// <summary>
    /// Client order book factory
    /// </summary>
    public class BinanceClientOrderBookFactory : ClientOrderBookFactory, IClientOrderBookFactory
    {
        /// <summary>
        /// ctor
        /// </summary>
        public BinanceClientOrderBookFactory(ILoggerFactory logger, IBinanceSharedApiClient api) : base(logger, api)
        {
        }

        /// <inheritdoc />
        public override IClientOrderBook Create(
            SharedSymbol symbol,
            int? levels = null,
            ExchangeParameters? exchangeParameters = null)
        {
            var config = new BookConfig(levels, null)
            {
                SkipSequenceCheckFirstUpdateAfterSnapshotSet = true,
                MinFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(100),
                MaxFirstBufferedUpdateWait = TimeSpan.FromMilliseconds(250),
            };
            return Create(symbol, config, exchangeParameters);
        }
    }
}
