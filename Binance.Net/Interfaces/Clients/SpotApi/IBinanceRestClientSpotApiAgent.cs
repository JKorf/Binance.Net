using Binance.Net.Objects.Models.Spot;

namespace Binance.Net.Interfaces.Clients.SpotApi
{
    /// <summary>
    /// Binance Spot Api-Agent Endpoints.
    /// </summary>
    public interface IBinanceRestClientSpotApiAgent
    {
        /// <summary>
        /// Query Client If The New User.
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/vip-and-institutional-oms/api/rest-api/spot#query-client-if-the-new-user" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/apiReferral/ifNewUser
        /// </para>
        /// </summary>
        /// <param name="apiAgentCode">Api Agent Code</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>USER DATA</returns>
        Task<HttpResult<BinanceIfNewUser>> GetIfNewUserAsync(string apiAgentCode,
            int? receiveWindow = null,
            CancellationToken ct = default);

    }
}
