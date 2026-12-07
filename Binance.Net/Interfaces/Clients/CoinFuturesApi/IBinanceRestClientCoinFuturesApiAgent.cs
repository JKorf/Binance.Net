using Binance.Net.Objects.Models.Futures;

namespace Binance.Net.Interfaces.Clients.CoinFuturesApi
{
    /// <summary>
    /// Binance Futures Api-Agent Endpoints.
    /// </summary>
    public interface IBinanceRestClientCoinFuturesApiAgent
    {
        /// <summary>
        /// Query Client If The New User.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/vip-and-institutional-oms/api/rest-api/futures#query-futures-client-new-user-status" /><br />
        /// <a href="https://developers.binance.com/zh-CN/docs/catalog/vip-and-institutional-oms/api/rest-api/futures#query-futures-client-new-user-status" /><br />
        /// Endpoint:<br />
        /// GET /fapi/v1/apiReferral/ifNewUser
        /// </para>
        /// </summary>
        /// <param name="brokerId">["<c>brokerId</c>"] Api Broker Id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>USER DATA</returns>
        Task<HttpResult<BinanceFuturesIfNewUser>> GetIfNewUserAsync(string brokerId,
            int? receiveWindow = null,
            CancellationToken ct = default);
    }
}

