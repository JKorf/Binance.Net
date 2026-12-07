using Binance.Net.Objects.Models;
using Binance.Net.Objects.Models.Spot.VipLoans;

namespace Binance.Net.Interfaces.Clients.GeneralApi
{
    /// <summary>
    /// Binance VIP Loan endpoints
    /// </summary>
    public interface IBinanceRestClientGeneralApiVipLoans
    {
        #region Market Data

        /// <summary>
        /// Gets VIP loan borrow interest rates
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/market-data#get-borrow-interest-rate" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/request/interestRate
        /// </para>
        /// </summary>
        /// <param name="loanAsset">Filter by loan asset</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan borrow interest rates</returns>
        Task<HttpResult<IEnumerable<BinanceVipLoanBorrowInterestRate>>> GetBorrowInterestRateAsync(string loanAsset, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets VIP loan interest rate history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/market-data#get-vip-loan-interest-rate-history" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/interestRateHistory
        /// </para>
        /// </summary>
        /// <param name="loanAsset">Filter by loan asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="limit">Page size limit</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan interest rate history</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanInterestRate>>> GetVipLoanInterestaRateHistoryAsync(string loanAsset, DateTime? startTime = null, DateTime? endTime = null, long? page = null, long? limit = null, long? receiveWindow = null, CancellationToken ct = default);
        
        /// <summary>
        /// Gets loanable asset data
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/market-data#get-loanable-assets-data" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/loanable/data
        /// </para>
        /// </summary>
        /// <param name="loanAsset">Filter by loan asset</param>
        /// <param name="vipLevel">User's vip level</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Loanable asset data</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanAsset>>> GetVipLoanAssetDataAsync(string? loanAsset = null, int? vipLevel = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets collateral asset data
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/market-data#get-collateral-asset-data" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/collateral/data
        /// </para>
        /// </summary>
        /// <param name="collateralAsset">Filter by collateral asset</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Collateral asset data</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanCollateralAsset>>> GetVipLoanCollateralAssetDataAsync(string? collateralAsset = null, long? receiveWindow = null, CancellationToken ct = default);

        #endregion

        #region User Data

        /// <summary>
        /// Gets VIP loan ongoing orders
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/user-information#get-vip-loan-ongoing-orders" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/ongoing/orders
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="collateralAccountId">Collateral account id</param>
        /// <param name="loanAsset">Loan asset</param>
        /// <param name="collateralAsset">Collateral asset</param>
        /// <param name="page">Current page</param>
        /// <param name="limit">Page size limit</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan ongoing orders</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanOngoingOrderData>>> GetVipLoanOngoinOrdersAsync(long? orderId = null, long? collateralAccountId = null, string? loanAsset = null, string? collateralAsset = null, long? page = null, long? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets VIP loan repayment history
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/user-information#get-vip-loan-repayment-history" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/repay/history
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="loanAsset">Loan asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="limit">Page size limit</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan repayment history</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanRepayHistoryData>>> GetVipLoanRepaymentHistoryAsync(long? orderId = null, string? loanAsset = null, DateTime? startTime = null, DateTime? endTime = null, long? page = null, long? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets VIP loan accrued interest
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/user-information#get-vip-loan-accrued-interest" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/accruedInterest
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="loanAsset">Loan asset</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Current page</param>
        /// <param name="limit">Page size limit</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan accrued interest</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanAccuredInterest>>> GetVipLoanAccuredInterestAsync(long? orderId = null, string? loanAsset = null, DateTime? startTime = null, DateTime? endTime = null, long? page = null, long? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets VIP loan collateral account information
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/user-information#check-vip-loan-collateral-account" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/collateral/account
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="collateralAccountId">Collateral account id</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan collateral account data</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanCollateralAccountLockedValue>>> GetVipLoanCollateralAccountAsync(long? orderId = null, long? collateralAccountId = null, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Gets VIP loan application status
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/user-information#query-application-status" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/request/data
        /// </para>
        /// </summary>
        /// <param name="page">Current page</param>
        /// <param name="limit">Page size limit</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>VIP loan application status</returns>
        Task<HttpResult<BinanceQueryRecords<BinanceVipLoanApplicationStatus>>> GetApplicationStatusAsync(long? page = null, long? limit = null, long? receiveWindow = null, CancellationToken ct = default);

        #endregion

        #region Trade

        /// <summary>
        /// Renews a VIP loan
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/trade#vip-loan-renew" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/renew
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="loanTerm">Loan term in days, 30/60</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Renewal result</returns>
        Task<HttpResult<BinanceVipLoanRenewData>> RenewVipLoanAsync(long orderId, int loanTerm, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Repays a VIP loan
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/trade#vip-loan-repay" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/repay
        /// </para>
        /// </summary>
        /// <param name="orderId">Order id</param>
        /// <param name="quantity">Quantity to repay</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Repay result</returns>
        Task<HttpResult<BinanceVipLoanRepayData>> RepayVipLoanAsync(long orderId, decimal quantity, long? receiveWindow = null, CancellationToken ct = default);

        /// <summary>
        /// Borrows a VIP loan
        /// <para>
        /// Docs:<br />
        /// <a href="https://developers.binance.com/en/docs/catalog/investment-and-services-vip-loan/api/rest-api/trade#vip-loan-borrow" /><br />
        /// Endpoint:<br />
        /// GET /sapi/v1/loan/vip/borrow
        /// </para>
        /// </summary>
        /// <param name="loanAccountId">Loan account id</param>
        /// <param name="loanAsset">Loan asset</param>
        /// <param name="loanQuantity">Loan quantity</param>
        /// <param name="collateralAccountId">Collateral account id</param>
        /// <param name="collateralAsset">Collateral asset</param>
        /// <param name="flexibleRate">Is flexible rate</param>
        /// <param name="loanTerm">Loan term in days, 30/60</param>
        /// <param name="receiveWindow">The receive window for which this request is active. When the request takes longer than this to complete the server will reject the request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Borrow result</returns>
        Task<HttpResult<BinanceVipLoanBorrowData>> BorrowVipLoanAsync(long loanAccountId, string loanAsset, decimal loanQuantity, string collateralAccountId, string collateralAsset, bool flexibleRate, int? loanTerm = null, long? receiveWindow = null, CancellationToken ct = default);

        #endregion

    }
}
