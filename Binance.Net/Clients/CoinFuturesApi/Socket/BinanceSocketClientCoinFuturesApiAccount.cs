using Binance.Net.Interfaces.Clients.CoinFuturesApi;
using Binance.Net.Objects;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Futures;
using Binance.Net.Objects.Models.Futures.Socket;
using Binance.Net.Objects.Sockets;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.TokenManagement;

namespace Binance.Net.Clients.CoinFuturesApi
{
    internal class BinanceSocketClientCoinFuturesApiAccount : IBinanceSocketClientCoinFuturesApiAccount
    {
        private readonly BinanceSocketClientCoinFuturesApi _client;
        private readonly ILogger _logger;

        internal BinanceSocketClientCoinFuturesApiAccount(ILogger logger, BinanceSocketClientCoinFuturesApi client)
        {
            _client = client;
            _logger = logger;
        }

        #region Queries

        #region Future Account Balance

        /// <inheritdoc />
        public async Task<QueryResult<BinanceResponse<BinanceCoinFuturesAccountBalance[]>>> GetBalancesAsync(long? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture));

            return await _client.QueryAsync<BinanceCoinFuturesAccountBalance[]>(_client.ClientOptions.Environment.CoinFuturesSocketApiAddress!.AppendPath("ws-dapi/v1"), $"account.balance", parameters, true, true, weight: 5, ct: ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Account Info

        /// <inheritdoc />
        public async Task<QueryResult<BinanceResponse<BinanceFuturesCoinAccountInfo>>> GetAccountInfoAsync(long? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture));
            return await _client.QueryAsync<BinanceFuturesCoinAccountInfo>(_client.ClientOptions.Environment.CoinFuturesSocketApiAddress!.AppendPath("ws-dapi/v1"), $"account.status", parameters, true, true, weight: 5, ct: ct).ConfigureAwait(false);
        }

        #endregion


        #endregion

        #region Streams

        #region User Data Streams

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            Action<DataEvent<BinanceFuturesStreamConfigUpdate>>? onConfigUpdate = null,
            Action<DataEvent<BinanceFuturesStreamMarginUpdate>>? onMarginUpdate = null,
            Action<DataEvent<BinanceFuturesStreamAccountUpdate>>? onAccountUpdate = null,
            Action<DataEvent<BinanceFuturesStreamOrderUpdate>>? onOrderUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onListenKeyExpired = null,
            Action<DataEvent<BinanceStrategyUpdate>>? onStrategyUpdate = null,
            Action<DataEvent<BinanceGridUpdate>>? onGridUpdate = null,
            Action<DataEvent<BinanceAlgoOrderUpdate>>? onAlgoOrderUpdate = null,
            CancellationToken ct = default)
            => await SubscribeToUserDataUpdatesAsync(
                null,
                onConfigUpdate, 
                onMarginUpdate, 
                onAccountUpdate, 
                onOrderUpdate, 
                onListenKeyExpired,
                onStrategyUpdate, 
                onGridUpdate, 
                onAlgoOrderUpdate,
                ct).ConfigureAwait(false);

        /// <inheritdoc />
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            string? listenKey,
            Action<DataEvent<BinanceFuturesStreamConfigUpdate>>? onConfigUpdate = null,
            Action<DataEvent<BinanceFuturesStreamMarginUpdate>>? onMarginUpdate = null,
            Action<DataEvent<BinanceFuturesStreamAccountUpdate>>? onAccountUpdate = null,
            Action<DataEvent<BinanceFuturesStreamOrderUpdate>>? onOrderUpdate = null,
            Action<DataEvent<BinanceStreamEvent>>? onListenKeyExpired = null,
            Action<DataEvent<BinanceStrategyUpdate>>? onStrategyUpdate = null,
            Action<DataEvent<BinanceGridUpdate>>? onGridUpdate = null,
            Action<DataEvent<BinanceAlgoOrderUpdate>>? onAlgoOrderUpdate = null,
            CancellationToken ct = default)
        {
            if (listenKey == null && !_client.Authenticated)
                return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, new NoApiCredentialsError());

            TokenLease? lease = null;
            if (listenKey == null)
            {
                var leaseResult = await _client.TokenManager.AcquireAsync(new TokenScope(
                    BinanceExchange.Metadata.Id,
                    _client.EnvironmentName,
                    "CoinFutures",
                    _client.ApiCredentials!.Credential!.Key), ct).ConfigureAwait(false);
                if (!leaseResult.Success)
                    return WebSocketResult.Fail<UpdateSubscription>(_client.Exchange, leaseResult.Error);

                lease = leaseResult.Data;
            }

            var subscription = new BinanceCoinFuturesUserDataSubscription(
                _logger,
                _client,
                listenKey,
                onOrderUpdate,
                onConfigUpdate,
                onMarginUpdate,
                onAccountUpdate,
                onListenKeyExpired,
                onStrategyUpdate,
                onGridUpdate,
                onAlgoOrderUpdate)
            {
                TokenLease = lease
            };
            return await _client.SubscribeInternalAsync(_client.BaseAddress, subscription, ct).ConfigureAwait(false);
        }

        #endregion

        #endregion
    }
}
