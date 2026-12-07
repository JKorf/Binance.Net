using Binance.Net.Enums;
using Binance.Net.Objects.Models.Spot.AutoInvest;

namespace Binance.Net.Interfaces.Clients.GeneralApi
{
    /// <summary>
    /// Binance Auto Invest endpoints
    /// </summary>
    public interface IBinanceRestClientGeneralApiAutoInvest
    {
        /// <summary>
        /// Gets auto invest source and target assets
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21450" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/all/asset
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Auto invest source and target assets</returns>
        Task<HttpResult<BinanceAutoInvestAssets>> GetSourceAndTargetAssetsAsync(CancellationToken ct = default);

        /// <summary>
        /// Gets source assets info
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21498" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/source-asset/list
        /// </para>
        /// </summary>
        /// <param name="targetAsset">Filter by target asset</param>
        /// <param name="usageType">Usage type, "RECURRING" or "ONE_TIME"</param>
        /// <param name="flexibleAllowedToUse">Allowed to be used for flexible</param>
        /// <param name="sourceType">MAIN_SITE (default) or TR (Turkey users)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Source assets information</returns>
        Task<HttpResult<BinanceAutoInvestSourceAssets>> GetSourceAssetsAsync(string usageType, string? targetAsset = null, bool? flexibleAllowedToUse = null, string? sourceType = null, CancellationToken ct = default);

        /// <summary>
        /// Gets target assets info
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21326" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/target-asset/list
        /// </para>
        /// </summary>
        /// <param name="targetAsset">Filter by target asset</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Target assets information</returns>
        Task<HttpResult<BinanceAutoInvestTargetAssets>> GetTargetAssetsAsync(string? targetAsset = null, int? page = null, int? pageSize = null, CancellationToken ct = default);
        /// <summary>
        /// Gets target asset ROIs
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21397" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/target-asset/roi/list
        /// </para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="roiType">ROI type</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Target asset ROI data</returns>
        Task<HttpResult<BinanceAutoInvestRoi[]>> GetTargetAssetRoisAsync(string asset, AutoInvestRoiType roiType, CancellationToken ct = default);
        /// <summary>
        /// Gets index info
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22339" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/index/info
        /// </para>
        /// </summary>
        /// <param name="indexId">The id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index information</returns>
        Task<HttpResult<BinanceAutoInvestIndex>> GetIndexInfoAsync(string indexId, CancellationToken ct = default);
        /// <summary>
        /// Gets auto invest plans
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21867" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/plan/list
        /// </para>
        /// </summary>
        /// <param name="planType">Type of plans</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Auto invest plans</returns>
        Task<HttpResult<BinanceAutoInvestPlan>> GetPlansAsync(AutoInvestPlanType planType, CancellationToken ct = default);

        /// <summary>
        /// Creates a one-time transaction
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22549" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/lending/auto-invest/one-off
        /// </para>
        /// </summary>
        /// <param name="sourceType">The source type, "MAIN_SITE" for normal, "TR" for Turkey users</param>
        /// <param name="requestId">Request id</param>
        /// <param name="subscriptionQuantity">The quantity to subscribe</param>
        /// <param name="sourceAsset">The source asset</param>
        /// <param name="flexibleAllowedToUse">true: use flexible wallet</param>
        /// <param name="indexId">Index id</param>
        /// <param name="subscriptionDetails">Subscription details of asset => percentage. Total percentage should add up to 100%</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>One-time transaction result</returns>
        Task<HttpResult<BinanceAutoInvestTradeResult>> OneTimeTransactionAsync(string sourceType, string requestId, decimal subscriptionQuantity, string sourceAsset, bool flexibleAllowedToUse, long indexId, Dictionary<string, decimal> subscriptionDetails, CancellationToken ct = default);

        /// <summary>
        /// Edits the status of a plan
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21807" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/lending/auto-invest/plan/edit-status
        /// </para>
        /// </summary>
        /// <param name="planId">The plan id</param>
        /// <param name="status">New status</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Edit status result</returns>
        Task<HttpResult<BinanceAutoInvestEditStatusResult>> EditPlanStatusAsync(long planId, AutoInvestPlanStatus status, CancellationToken ct = default);

        /// <summary>
        /// Edits a plan
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21707" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/lending/auto-invest/plan/edit
        /// </para>
        /// </summary>
        /// <param name="planId">The plan id</param>
        /// <param name="subscriptionQuantity">The quantity</param>
        /// <param name="subscriptionCycle">The cycle</param>
        /// <param name="subscriptionStartDay">Start day, 1..31. Required if cycle is monthly</param>
        /// <param name="subscriptionStartWeekday">Start weekday, required if cycle is Weekly or Bi-Weekly</param>
        /// <param name="subscriptionStartTime">Start hour, 1..24</param>
        /// <param name="sourceAsset">Source asset</param>
        /// <param name="flexibleAllowedToUse">True:use flexible wallet</param>
        /// <param name="subscriptionDetails">Subscription details of asset => percentage. Total percentage should add up to 100%</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Edit plan result</returns>
        Task<HttpResult<BinanceAutoInvestEditResult>> EditPlanAsync(string planId, decimal subscriptionQuantity, AutoInvestSubscriptionCycle subscriptionCycle, string sourceAsset, Dictionary<string, decimal> subscriptionDetails, int? subscriptionStartDay = null, string? subscriptionStartWeekday = null, int? subscriptionStartTime = null, bool? flexibleAllowedToUse = null, CancellationToken ct = default);

        /// <summary>
        /// Redeems an index-linked plan
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22706" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/lending/auto-invest/redeem
        /// </para>
        /// </summary>
        /// <param name="indexId">The index id</param>
        /// <param name="requestId">Request id</param>
        /// <param name="redemptionPercentage">Redemption percentage</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Redemption result</returns>
        Task<HttpResult<BinanceAutoInvestRedemptionResult>> RedeemIndexLinkedPlanAsync(string indexId, string requestId, int redemptionPercentage, CancellationToken ct = default);

        /// <summary>
        /// Gets subscription transaction history
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22207" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/history/list
        /// </para>
        /// </summary>
        /// <param name="planId">Filter by plan id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="targetAsset">Filter by target asset</param>
        /// <param name="planType">Filter by plan type</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Subscription transaction history</returns>
        Task<HttpResult<BinanceAutoInvestPlanTransactions>> GetSubscriptionTransactionHistoryAsync(long? planId = null, DateTime? startTime = null, DateTime? endTime = null, string? targetAsset = null, AutoInvestPlanType? planType = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Gets one-time transaction status
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22649" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/one-off/status
        /// </para>
        /// </summary>
        /// <param name="transactionId">Transaction id</param>
        /// <param name="requestId">Request id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>One-time transaction status</returns>
        Task<HttpResult<BinanceAutoInvestOneTimeTransactionStatus>> GetOneTimeTransactionStatusAsync(long transactionId, string requestId, CancellationToken ct = default);

        /// <summary>
        /// Creates a new investment plan
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L21588" /><br />
        /// Endpoint:<br />
        /// POST /sapi/v1/lending/auto-invest/plan/add
        /// </para>
        /// </summary>
        /// <param name="sourceType">Source type, "MAIN_SITE" for normal, "TR" for Turkey users</param>
        /// <param name="requestId">Request id</param>
        /// <param name="planType">Plan type</param>
        /// <param name="subscriptionQuantity">Subscription quantity</param>
        /// <param name="subscriptionCycle">Subscription cycle</param>
        /// <param name="subscriptionStartDay">Subscription start day, 1..31. Required when cycle is montly</param>
        /// <param name="subscriptionStartWeekday">Subscription start weekday, "MON" .. "SUN". Required when cycle is Weekly or BiWeekly</param>
        /// <param name="subscriptionStartTime">Subscription start time hour, 0..24</param>
        /// <param name="sourceAsset">Source asset</param>
        /// <param name="flexibleAllowedToUse">True: flexible wallet</param>
        /// <param name="subscriptionDetails">Subscription details of asset => percentage. Total percentage should add up to 100%</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Create plan result</returns>
        Task<HttpResult<BinanceAutoInvestTradeResult>> CreatePlanAsync(string sourceType, AutoInvestPlanType planType, decimal subscriptionQuantity, AutoInvestSubscriptionCycle subscriptionCycle, int subscriptionStartTime, string sourceAsset, Dictionary<string, decimal> subscriptionDetails, string? requestId = null, int? subscriptionStartDay = null, string? subscriptionStartWeekday = null, bool? flexibleAllowedToUse = null, CancellationToken ct = default);

        /// <summary>
        /// Gets index-linked plan redemption history
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22768" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/redeem/history
        /// </para>
        /// </summary>
        /// <param name="requestId">Request id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index-linked plan redemption history</returns>
        Task<HttpResult<BinanceAutoInvestRedemption[]>> GetIndexLinkedPlanRedemptionHistoryAsync(long requestId, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// Gets holding details of a plan
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22023" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/plan/id
        /// </para>
        /// </summary>
        /// <param name="planId">Filter by plan id</param>
        /// <param name="requestId">Request id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Plan holdings details</returns>
        Task<HttpResult<BinanceAutoInvestPlanHoldings>> GetPlanHoldingsAsync(long? planId = null, string? requestId = null, CancellationToken ct = default);

        /// <summary>
        /// Gets index-linked plan position details
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22409" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/index/user-summary
        /// </para>
        /// </summary>
        /// <param name="indexId">The index id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index-linked plan position details</returns>
        Task<HttpResult<BinanceAutoInvestIndexPlanPosition>> GetIndexLinkedPlanPositionDetailsAsync(long indexId, CancellationToken ct = default);

        /// <summary>
        /// Gets index-linked plan rebalance history
        /// <para>
        /// Docs:<br />
        /// <a href="https://github.com/binance/binance-api-swagger/blob/b6efbd19f529f1fbcdb9a4f5a042ce69a641cfb9/spot_api.yaml#L22864" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/lending/auto-invest/rebalance/history
        /// </para>
        /// </summary>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="pageSize">Page size</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Index-linked plan rebalance history</returns>
        Task<HttpResult<BinanceAutoInvestRebalanceInfo[]>> GetIndexLinkedPlanRebalanceHistoryAsync(DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

    }
}
