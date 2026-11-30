using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;

namespace Binance.Net.Clients.UsdFuturesApi
{
    internal partial class BinanceSocketClientUsdFuturesSharedApi
    {
        #region Subscribe To Leverage Updates

        public SubscribeLeverageOptions SubscribeLeverageOptions { get; }
            = new SubscribeLeverageOptions(_exchangeName, true);
        public async Task<WebSocketResult<UpdateSubscription>> SubscribeToLeverageUpdatesAsync(SubscribeLeverageRequest request, Action<DataEvent<SharedLeverageUpdate[]>> handler, CancellationToken ct)
        {
            var validationError = SubscribeLeverageOptions.ValidateRequest(request, this);
            if (validationError != null)
                return WebSocketResult.Fail<UpdateSubscription>(Exchange, validationError);

            var result = await _api.Account.SubscribeToUserDataUpdatesAsync(
                onLeverageUpdate: update =>
                {
                    // A multi-assets mode change comes in the same event without leverage data
                    var data = update.Data.LeverageUpdateData;
                    if (data?.Symbol == null)
                        return;

                    handler(update.ToType(new[] {
                        new SharedLeverageUpdate(
                            ExchangeSymbolCache.ParseSymbol(_topicId, _api.EnvironmentName, null, data.Symbol),
                            data.Symbol,
                            data.Leverage)
                    }));
                },
                ct: ct).ConfigureAwait(false);

            return result;
        }

        #endregion
    }
}
