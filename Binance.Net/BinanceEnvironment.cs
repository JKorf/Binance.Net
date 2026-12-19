using Binance.Net.Objects;

namespace Binance.Net
{
    /// <summary>
    /// Binance environments
    /// </summary>
    public class BinanceEnvironment : TradeEnvironment
    {
        /// <summary>
        /// Spot Rest API address
        /// </summary>
        public string SpotRestAddress { get; }

        /// <summary>
        /// Spot Socket Streams address
        /// </summary>
        public string SpotSocketStreamAddress { get; }

        /// <summary>
        /// Spot Socket API address
        /// </summary>
        public string SpotSocketApiAddress { get; }

        /// <summary>
        /// Margin user data stream (v2) socket address, null when the environment has no margin API
        /// </summary>
        public string? MarginUserDataStreamAddress { get; }

        /// <summary>
        /// Usd futures Rest address
        /// </summary>
        public string? UsdFuturesRestAddress { get; }

        /// <summary>
        /// Usd futures Socket address
        /// </summary>
        public string? UsdFuturesSocketAddress { get; }

        /// <summary>
        /// Usd futures Socket address for the request API
        /// </summary>
        public string? UsdFuturesSocketApiAddress { get; }

        /// <summary>
        /// Coin futures Rest address
        /// </summary>
        public string? CoinFuturesRestAddress { get; }

        /// <summary>
        /// Coin futures Socket address
        /// </summary>
        public string? CoinFuturesSocketAddress { get; }

        /// <summary>
        /// Coin futures Socket address for the request API
        /// </summary>
        public string? CoinFuturesSocketApiAddress { get; }

        /// <summary>
        /// ctor for DI, use <see cref="CreateCustom"/> for creating a custom environment
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public BinanceEnvironment() : base(TradeEnvironmentNames.Live)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        { }

        /// <summary>
        /// Get the Binance environment by name
        /// </summary>
        public static BinanceEnvironment? GetEnvironmentByName(string? name)
         => name switch
         {
             TradeEnvironmentNames.Live => Live,
             TradeEnvironmentNames.Testnet => Testnet,
             "demo" => Demo,
             "us" => Us,
             "" => Live,
             null => Live,
             _ => default
         };

        internal BinanceEnvironment(
            string name,
            string spotRestAddress,
            string spotSocketStreamAddress,
            string spotSocketApiAddress,
            string? marginUserDataStreamAddress,
            string? usdFuturesRestAddress,
            string? usdFuturesSocketAddress,
            string? usdFuturesSocketApiAddress,
            string? coinFuturesRestAddress,
            string? coinFuturesSocketAddress,
            string? coinFuturesSocketApiAddress) :
            base(name)
        {
            SpotRestAddress = spotRestAddress;
            SpotSocketStreamAddress = spotSocketStreamAddress;
            SpotSocketApiAddress = spotSocketApiAddress;
            MarginUserDataStreamAddress = marginUserDataStreamAddress;
            UsdFuturesRestAddress = usdFuturesRestAddress;
            UsdFuturesSocketAddress = usdFuturesSocketAddress;
            UsdFuturesSocketApiAddress = usdFuturesSocketApiAddress;
            CoinFuturesRestAddress = coinFuturesRestAddress;
            CoinFuturesSocketAddress = coinFuturesSocketAddress;
            CoinFuturesSocketApiAddress = coinFuturesSocketApiAddress;
        }

        /// <summary>
        /// Available environment names
        /// </summary>
        /// <returns></returns>
        public static string[] All => [Live.Name, Testnet.Name, Demo.Name, Us.Name];

        /// <summary>
        /// Live environment
        /// </summary>
        public static BinanceEnvironment Live { get; }
            = new BinanceEnvironment(TradeEnvironmentNames.Live,
                                     BinanceApiAddresses.Default.RestClientAddress,
                                     BinanceApiAddresses.Default.SocketClientStreamAddress,
                                     BinanceApiAddresses.Default.SocketClientApiAddress,
                                     BinanceApiAddresses.Default.MarginUserDataStreamClientAddress,
                                     BinanceApiAddresses.Default.UsdFuturesRestClientAddress,
                                     BinanceApiAddresses.Default.UsdFuturesSocketClientAddress,
                                     BinanceApiAddresses.Default.UsdFuturesSocketApiClientAddress,
                                     BinanceApiAddresses.Default.CoinFuturesRestClientAddress,
                                     BinanceApiAddresses.Default.CoinFuturesSocketClientAddress,
                                     BinanceApiAddresses.Default.CoinFuturesSocketApiClientAddress);

        /// <summary>
        /// Testnet environment
        /// </summary>
        public static BinanceEnvironment Testnet { get; }
            = new BinanceEnvironment(TradeEnvironmentNames.Testnet,
                                     BinanceApiAddresses.TestNet.RestClientAddress,
                                     BinanceApiAddresses.TestNet.SocketClientStreamAddress,
                                     BinanceApiAddresses.TestNet.SocketClientApiAddress,
                                     BinanceApiAddresses.TestNet.MarginUserDataStreamClientAddress,
                                     BinanceApiAddresses.TestNet.UsdFuturesRestClientAddress,
                                     BinanceApiAddresses.TestNet.UsdFuturesSocketClientAddress,
                                     BinanceApiAddresses.TestNet.UsdFuturesSocketApiClientAddress,
                                     BinanceApiAddresses.TestNet.CoinFuturesRestClientAddress,
                                     BinanceApiAddresses.TestNet.CoinFuturesSocketClientAddress,
                                     BinanceApiAddresses.TestNet.CoinFuturesSocketApiClientAddress);

        /// <summary>
        /// Demo environment
        /// </summary>
        public static BinanceEnvironment Demo { get; }
          = new BinanceEnvironment("demo",
                                   BinanceApiAddresses.Demo.RestClientAddress,
                                   BinanceApiAddresses.Demo.SocketClientStreamAddress,
                                   BinanceApiAddresses.Demo.SocketClientApiAddress,
                                   BinanceApiAddresses.Demo.MarginUserDataStreamClientAddress,
                                   BinanceApiAddresses.Demo.UsdFuturesRestClientAddress,
                                   BinanceApiAddresses.Demo.UsdFuturesSocketClientAddress,
                                   BinanceApiAddresses.Demo.UsdFuturesSocketApiClientAddress,
                                   BinanceApiAddresses.Demo.CoinFuturesRestClientAddress,
                                   BinanceApiAddresses.Demo.CoinFuturesSocketClientAddress,
                                   BinanceApiAddresses.Demo.CoinFuturesSocketApiClientAddress);

        /// <summary>
        /// Binance.us environment
        /// </summary>
        public static BinanceEnvironment Us { get; }
            = new BinanceEnvironment("us",
                                     BinanceApiAddresses.Us.RestClientAddress,
                                     BinanceApiAddresses.Us.SocketClientStreamAddress,
                                     BinanceApiAddresses.Us.SocketClientApiAddress,
                                     null,
                                     null,
                                     null,
                                     null,
                                     null,
                                     null,
                                     null);

        /// <summary>
        /// Create a custom environment
        /// </summary>
        public static BinanceEnvironment CreateCustom(
                        string name,
                        string spotRestAddress,
                        string spotSocketStreamsAddress,
                        string spotSocketApiAddress,
                        string? marginUserDataStreamAddress,
                        string? usdFuturesRestAddress,
                        string? usdFuturesSocketAddress,
                        string? usdFuturesSocketApiAddress,
                        string? coinFuturesRestAddress,
                        string? coinFuturesSocketAddress,
                        string? coinFuturesSocketApiAddress)
            => new BinanceEnvironment(name, spotRestAddress, spotSocketStreamsAddress, spotSocketApiAddress, marginUserDataStreamAddress, usdFuturesRestAddress, usdFuturesSocketAddress, usdFuturesSocketApiAddress, coinFuturesRestAddress, coinFuturesSocketAddress, coinFuturesSocketApiAddress);
    }
}
