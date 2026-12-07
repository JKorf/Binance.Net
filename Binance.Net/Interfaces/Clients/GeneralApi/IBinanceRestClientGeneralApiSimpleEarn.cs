using Binance.Net.Enums;
using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Spot.SimpleEarn;

namespace Binance.Net.Interfaces.Clients.GeneralApi
{
    /// <summary>
    /// Binance simple earn endpoints
    /// </summary>
    public interface IBinanceRestClientGeneralApiSimpleEarn
    {
        /// <summary>
        /// Get a list of simple earn flexible products
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-simple-earn-flexible-product-list" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/list
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible product list</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnFlexibleProduct>>> GetFlexibleProductsAsync(string? asset = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Get a list of simple earn locked products
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-simple-earn-locked-product-list" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/list
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked product list</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnLockedProduct>>> GetLockedProductsAsync(string? asset = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Subscribes to a flexible product
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#subscribe-flexible-product" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/flexible/subscribe
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="autoSubscribe">Auto subscribe, default true</param>
        /// <param name="sourceAccount">Source account</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Subscription result</returns>
        Task<HttpResult<BinanceSimpleEarnPurchase>> SubscribeFlexibleProductAsync(string productId, decimal quantity, bool? autoSubscribe = null, AccountSource? sourceAccount = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Subscribes to a locked product
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#subscribe-locked-product" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/locked/subscribe
        /// </para>
        /// </summary>
        /// <param name="projectId">Project id</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="autoSubscribe">Auto subscribe, default true</param>
        /// <param name="sourceAccount">Source account</param>
        /// <param name="redeemDestination">Redeem destination, default "Flexible"</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Subscription result</returns>
        Task<HttpResult<BinanceSimpleEarnPurchase>> SubscribeLockedProductAsync(string projectId, decimal quantity, bool? autoSubscribe = null, AccountSource? sourceAccount = null, RedeemDestination? redeemDestination = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Redeems a flexible product
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#redeem-flexible-product" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/flexible/redeem
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="redeemAll">Whether to redeem all. If not then quantity should be specified</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="destinationAccount">Destination account</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Redemption result</returns>
        Task<HttpResult<BinanceSimpleEarnRedemption>> RedeemFlexibleProductAsync(string productId, bool? redeemAll = null, decimal? quantity = null, AccountSource? destinationAccount = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Redeems a locked product
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#redeem-locked-product" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/locked/redeem
        /// </para>
        /// </summary>
        /// <param name="positionId">Position id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Redemption result</returns>
        Task<HttpResult<BinanceSimpleEarnRedemption>> RedeemLockedProductAsync(string positionId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets flexible product position info
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-product-position" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/position
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset</param>
        /// <param name="productId">Filter by product id</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible product positions</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnFlexiblePosition>>> GetFlexibleProductPositionsAsync(string? asset = null, string? productId = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets locked product position info
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-product-position" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/position
        /// </para>
        /// </summary>
        /// <param name="asset">Filter by asset</param>
        /// <param name="positionId">Filter by position id</param>
        /// <param name="projectId">Filter by project id</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked product positions</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnLockedPosition>>> GetLockedProductPositionsAsync(string? asset = null, string? positionId = null, string? projectId = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn account info
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#simple-account" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/account
        /// </para>
        /// </summary>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Simple Earn account information</returns>
        Task<HttpResult<BinanceSimpleEarnAccount>> GetAccountAsync(long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn flexible product subscription records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-subscription-record" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/history/subscriptionRecord
        /// </para>
        /// </summary>
        /// <param name="productId">Filter by product id</param>
        /// <param name="purchaseId">Filter by purchase id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible product subscription records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnFlexibleRecord>>> GetFlexibleSubscriptionRecordsAsync(string? productId = null, string? purchaseId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn locked product subscription records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-subscription-record" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/history/subscriptionRecord
        /// </para>
        /// </summary>
        /// <param name="purchaseId">Filter by purchase id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked product subscription records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnLockedRecord>>> GetLockedSubscriptionRecordsAsync(string? purchaseId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn flexible product redemption records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-redemption-record" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/history/redemptionRecord
        /// </para>
        /// </summary>
        /// <param name="productId">Filter by product id</param>
        /// <param name="redeemId">Filter by redeem id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible product redemption records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnFlexibleRedemptionRecord>>> GetFlexibleRedemptionRecordsAsync(string? productId = null, string? redeemId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn locked product redemption records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-redemption-record" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/history/redemptionRecord
        /// </para>
        /// </summary>
        /// <param name="positionId">Filter by position id</param>
        /// <param name="redeemId">Filter by redeem id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked product redemption records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnLockedRedemptionRecord>>> GetLockedRedemptionRecordsAsync(string? positionId = null, string? redeemId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn flexible product reward records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-rewards-history" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/history/rewardsRecord
        /// </para>
        /// </summary>
        /// <param name="type">Type of rewards</param>
        /// <param name="productId">Filter by product id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible product reward records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnFlexibleRewardRecord>>> GetFlexibleRewardRecordsAsync(RewardType type, string? productId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets Simple Earn locked product reward records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-rewards-history" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/history/rewardsRecord
        /// </para>
        /// </summary>
        /// <param name="positionId">Position id</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked product reward records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnLockedRewardRecord>>> GetLockedRewardRecordsAsync(string? positionId = null, string? asset = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Sets flexible product auto-subscribe toggle
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#set-flexible-auto-subscribe" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/flexible/setAutoSubscribe
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="autoSubscribe">Auto subscribe enabled or not</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Operation result</returns>
        Task<HttpResult<BinanceSimpleEarnResult>> SetFlexibleAutoSubscribeAsync(string productId, bool autoSubscribe, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Sets locked product auto-subscribe toggle
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#set-locked-auto-subscribe" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/locked/setAutoSubscribe
        /// </para>
        /// </summary>
        /// <param name="positionId">Position id</param>
        /// <param name="autoSubscribe">Auto subscribe enabled or not</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Operation result</returns>
        Task<HttpResult<BinanceSimpleEarnResult>> SetLockedAutoSubscribeAsync(string positionId, bool autoSubscribe, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets flexible product personal quota left
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-personal-left-quota" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/personalLeftQuota
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Remaining personal quota</returns>
        Task<HttpResult<BinanceSimpleEarnPersonalQuotaLeft>> GetFlexiblePersonalQuotaLeftAsync(string productId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets locked product personal quota left
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-personal-left-quota" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/personalLeftQuota
        /// </para>
        /// </summary>
        /// <param name="projectId">Project id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Remaining personal quota</returns>
        Task<HttpResult<BinanceSimpleEarnPersonalQuotaLeft>> GetLockedPersonalQuotaLeftAsync(string projectId, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets flexible subscription preview
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-flexible-subscription-preview" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/subscriptionPreview
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Flexible subscription preview</returns>
        Task<HttpResult<BinanceSimpleEarnFlexiblePreview>> GetFlexibleSubscriptionPreviewAsync(string productId, decimal quantity, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets locked subscription preview
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-locked-subscription-preview" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/locked/subscriptionPreview
        /// </para>
        /// </summary>
        /// <param name="projectId">Project id</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="autoSubscribe">Auto subscribe</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Locked subscription preview</returns>
        Task<HttpResult<BinanceSimpleEarnLockedPreview[]>> GetLockedSubscriptionPreviewAsync(string projectId, decimal quantity, bool? autoSubscribe = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Sets locked redeem option
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#set-locked-product-redeem-option" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/simple-earn/locked/setRedeemOption
        /// </para>
        /// </summary>
        /// <param name="positionId">Position id</param>
        /// <param name="redeemDestination">Account for redemption, SPOT or FLEXIBLE</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Operation result</returns>
        Task<HttpResult<BinanceSimpleEarnResult>> SetLockedRedeemOptionAsync(string positionId, RedeemDestination redeemDestination, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets rate history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-rate-history" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/history/rateHistory
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="aprPeriod">APR period</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Rate history records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnRateRecord>>> GetRateHistoryAsync(string productId, AprPeriod? aprPeriod = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets collateral records
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-simple-earn/api/rest-api/flexible-locked#get-collateral-record" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/simple-earn/flexible/history/collateralRecord
        /// </para>
        /// </summary>
        /// <param name="productId">Product id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Collateral records</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceSimpleEarnCollateralRecord>>> GetCollateralRecordsAsync(string productId, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, long? receiveWindow = null, CancellationToken ct = default);
    }
}
