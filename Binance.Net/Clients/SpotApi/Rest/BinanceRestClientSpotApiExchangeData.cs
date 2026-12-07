using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Binance.Net.Enums;
using Binance.Net.Interfaces;
using Binance.Net.Interfaces.Clients.SpotApi;
using Binance.Net.Objects.Internal;
using Binance.Net.Objects.Models.Spot;
using Binance.Net.Objects.Models.Spot.Blvt;
using Binance.Net.Objects.Models.Spot.Convert;
using Binance.Net.Objects.Models.Spot.IsolatedMargin;
using Binance.Net.Objects.Models.Spot.Margin;

namespace Binance.Net.Clients.SpotApi
{
    /// <inheritdoc />
    internal class BinanceRestClientSpotApiExchangeData : IBinanceRestClientSpotApiExchangeData
    {
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();

        private readonly ILogger _logger;

        private readonly BinanceRestClientSpotApi _baseClient;

        internal BinanceRestClientSpotApiExchangeData(ILogger logger, BinanceRestClientSpotApi baseClient)
        {
            _logger = logger;
            _baseClient = baseClient;
        }

        #region Test Connectivity

        /// <inheritdoc />
        public async Task<HttpResult<long>> PingAsync(CancellationToken ct = default)
        {
            var sw = Stopwatch.StartNew();
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ping", BinanceExchange.RateLimiter.SpotRestIp);
            var result = await _baseClient.SendAsync<object>(request, null, ct).ConfigureAwait(false);
            sw.Stop();
            return result.Success ? HttpResult.Ok(result, sw.ElapsedMilliseconds) : HttpResult.Fail<long>(result);
        }

        #endregion

        #region Check Server Time

        /// <inheritdoc />
        public async Task<HttpResult<DateTime>> GetServerTimeAsync(
            CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/time", BinanceExchange.RateLimiter.SpotRestIp);
            var result = await _baseClient.SendAsync<BinanceCheckTime>(request, null, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DateTime>(result);

            return HttpResult.Ok(result, result.Data.ServerTime);
        }

        #endregion

        #region Exchange Information

        /// <inheritdoc />
        public Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default)
             => GetExchangeInfoAsync(Array.Empty<string>(), returnPermissionSets, symbolStatus, ct);

        /// <inheritdoc />
        public Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(string symbol, bool? returnPermissionSets = null, CancellationToken ct = default)
             => GetExchangeInfoAsync(new string[] { symbol }, returnPermissionSets, null, ct);

        /// <inheritdoc />
        public Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(PermissionType permission, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default)
             => GetExchangeInfoAsync(new PermissionType[] { permission }, returnPermissionSets, symbolStatus, ct);

        /// <inheritdoc />
        public async Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(PermissionType[] permissions, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("showPermissionSets", returnPermissionSets?.ToString().ToLowerInvariant());
            parameters.Add("symbolStatus", symbolStatus);

            if (permissions.Length > 1)
            {
                List<string> list = new List<string>();
                foreach (var permission in permissions)
                {
                    list.Add($"\"{permission.ToString().ToUpper()}\"");
                }

                parameters.Add("permissions", list.ToArray());
            }
            else if (permissions.Any())
            {
                parameters.Add("permissions", permissions.First().ToString().ToUpper());
            }

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/exchangeInfo", BinanceExchange.RateLimiter.SpotRestIp, 20, false, arraySerialization: ArrayParametersSerialization.JsonArray);
            var exchangeInfoResult = await _baseClient.SendAsync<BinanceExchangeInfo>(request, parameters, ct).ConfigureAwait(false);
            if (!exchangeInfoResult.Success)
                return exchangeInfoResult;

            _baseClient._exchangeInfo = exchangeInfoResult.Data;
            _baseClient._lastExchangeInfoUpdate = DateTime.UtcNow;
            _logger.Log(LogLevel.Information, "Trade rules updated");
            return exchangeInfoResult;
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinanceExchangeInfo>> GetExchangeInfoAsync(IEnumerable<string> symbols, bool? returnPermissionSets = null, SymbolStatus? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("showPermissionSets", returnPermissionSets?.ToString().ToLowerInvariant());
            parameters.Add("symbolStatus", symbolStatus);

            if (symbols.Count() > 1)
            {
                parameters.Add("symbols", JsonSerializer.Serialize(symbols.ToArray(), (JsonTypeInfo<string[]>)BinanceExchange._serializerContext.GetTypeInfo(typeof(string[]))!));
            }
            else if (symbols.Any())
            {
                parameters.Add("symbol", symbols.First());
            }

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/exchangeInfo", BinanceExchange.RateLimiter.SpotRestIp, 20, false, arraySerialization: ArrayParametersSerialization.Array);
            var exchangeInfoResult = await _baseClient.SendAsync<BinanceExchangeInfo>(request, parameters, ct).ConfigureAwait(false);
            if (!exchangeInfoResult.Success)
                return exchangeInfoResult;

            _baseClient._exchangeInfo = exchangeInfoResult.Data;
            _baseClient._lastExchangeInfoUpdate = DateTime.UtcNow;
            _logger.Log(LogLevel.Information, "Trade rules updated");
            return exchangeInfoResult;
        }

        #endregion

        #region System status
        /// <inheritdoc />
        public async Task<HttpResult<BinanceSystemStatus>> GetSystemStatusAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/system/status", BinanceExchange.RateLimiter.SpotRestIp);
            return await _baseClient.SendAsync<BinanceSystemStatus>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Asset Details
        /// <inheritdoc />
        public async Task<HttpResult<Dictionary<string, BinanceAssetDetails>>> GetAssetDetailsAsync(int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/asset/assetDetail", BinanceExchange.RateLimiter.SpotRestIp, 1, true);
            return await _baseClient.SendAsync<Dictionary<string, BinanceAssetDetails>>(request, parameters, ct).ConfigureAwait(false);
        }
        #endregion

        #region Get products

        /// <inheritdoc />
        public async Task<HttpResult<BinanceProduct[]>> GetProductsAsync(CancellationToken ct = default)
        {
            var url = _baseClient.ClientOptions.Environment.SpotRestAddress.Replace("api.", "www.");
            var request = _definitions.GetOrCreate(HttpMethod.Get, url, "bapi/asset/v2/public/asset-service/product/get-products");
            var data = await _baseClient.SendAsync<BinanceExchangeApiWrapper<BinanceProduct[]>>(request, null, ct).ConfigureAwait(false);
            if (!data.Success)
                return HttpResult.Fail<BinanceProduct[]>(data);

            if (!data.Data.Success)
                return HttpResult.Fail<BinanceProduct[]>(data, new ServerError(data.Data.Code.ToString(), _baseClient.GetErrorInfo(data.Data.Code, data.Data.Message + " - " + data.Data.MessageDetail)));

            return HttpResult.Ok(data, data.Data.Data);
        }
        #endregion

        #region Order Book

        /// <inheritdoc />
        public async Task<HttpResult<BinanceOrderBook>> GetOrderBookAsync(string symbol, int? limit = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 7500);
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));
            var requestWeight = limit == null ? 5 : limit <= 100 ? 5 : limit <= 500 ? 25 : limit <= 1000 ? 50 : limit <= 5000 ? 250 : 500;

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/depth", BinanceExchange.RateLimiter.SpotRestIp, requestWeight);
            var result = await _baseClient.SendAsync<BinanceOrderBook>(request, parameters, ct, requestWeight).ConfigureAwait(false);
            if (result.Success)
                result.Data.Symbol = symbol;
            return result;
        }

        #endregion

        #region Recent Trades List

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceRecentTrade[]>> GetRecentTradesAsync(string symbol, int? limit = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1000);

            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/trades", BinanceExchange.RateLimiter.SpotRestIp, 25);
            var result = await _baseClient.SendAsync<BinanceRecentTradeQuote[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceRecentTrade[]>(result);

            return HttpResult.Ok<IBinanceRecentTrade[]>(result, result.Data);
        }

        #endregion

        #region Old Trade Lookup

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceRecentTrade[]>> GetTradeHistoryAsync(string symbol, int? limit = null, long? fromId = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1000);
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));
            parameters.AddOptionalParameter("fromId", fromId?.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/historicalTrades", BinanceExchange.RateLimiter.SpotRestIp, 25);
            var result = await _baseClient.SendAsync<BinanceRecentTradeQuote[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceRecentTrade[]>(result);

            return HttpResult.Ok<IBinanceRecentTrade[]>(result, result.Data);
        }

        #endregion

        #region Compressed/Aggregate Trades List

        /// <inheritdoc />
        public async Task<HttpResult<BinanceAggregatedTrade[]>> GetAggregatedTradeHistoryAsync(string symbol, long? fromId = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1000);

            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            parameters.AddOptionalParameter("fromId", fromId?.ToString(CultureInfo.InvariantCulture));
            parameters.AddOptionalParameter("startTime", DateTimeConverter.ConvertToMilliseconds(startTime));
            parameters.AddOptionalParameter("endTime", DateTimeConverter.ConvertToMilliseconds(endTime));
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/aggTrades", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinanceAggregatedTrade[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Kline/Candlestick Data

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1500);
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) {
                { "symbol", symbol },
            };
            parameters.Add("interval", interval);
            parameters.AddOptionalParameter("startTime", DateTimeConverter.ConvertToMilliseconds(startTime));
            parameters.AddOptionalParameter("endTime", DateTimeConverter.ConvertToMilliseconds(endTime));
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/klines", BinanceExchange.RateLimiter.SpotRestIp, 2);
            var result = await _baseClient.SendAsync<BinanceSpotKline[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceKline[]>(result);

            return HttpResult.Ok<IBinanceKline[]>(result, result.Data);
        }

        #endregion

        #region UI Kline Data

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceKline[]>> GetUiKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1500);
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) {
                { "symbol", symbol },
            };
            parameters.Add("interval", interval);
            parameters.AddOptionalParameter("startTime", DateTimeConverter.ConvertToMilliseconds(startTime));
            parameters.AddOptionalParameter("endTime", DateTimeConverter.ConvertToMilliseconds(endTime));
            parameters.AddOptionalParameter("limit", limit?.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/uiKlines", BinanceExchange.RateLimiter.SpotRestIp, 2);
            var result = await _baseClient.SendAsync<BinanceSpotKline[]>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceKline[]>(result);

            return HttpResult.Ok<IBinanceKline[]>(result, result.Data);
        }

        #endregion

        #region Current Average Price

        /// <inheritdoc />
        public async Task<HttpResult<BinanceAveragePrice>> GetCurrentAvgPriceAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/avgPrice", BinanceExchange.RateLimiter.SpotRestIp, 2);
            return await _baseClient.SendAsync<BinanceAveragePrice>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region 24hr Ticker Price Change Statistics

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceTick>> GetTickerAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/24hr", BinanceExchange.RateLimiter.SpotRestIp, 1);
            var result = await _baseClient.SendAsync<Binance24HPrice>(request, parameters, ct, 1).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceTick>(result);

            return HttpResult.Ok<IBinanceTick>(result, result.Data);
        }

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceTick[]>> GetTickersAsync(IEnumerable<string> symbols, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbols", $"[{string.Join(",", symbols.Select(s => $"\"{s}\""))}]" } };
            parameters.Add("symbolStatus", symbolStatus);
            var symbolCount = symbols.Count();
            var weight = symbolCount <= 20 ? 2 : symbolCount <= 100 ? 40 : 80;

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/24hr", BinanceExchange.RateLimiter.SpotRestIp, weight);
            var result = await _baseClient.SendAsync<Binance24HPrice[]>(request, parameters, ct, weight).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceTick[]>(result);

            return HttpResult.Ok<IBinanceTick[]>(result, result.Data);
        }

        /// <inheritdoc />
        public async Task<HttpResult<IBinanceTick[]>> GetTickersAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbolStatus", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/24hr", BinanceExchange.RateLimiter.SpotRestIp, 80);
            var result = await _baseClient.SendAsync<Binance24HPrice[]>(request, parameters, ct, 80).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinanceTick[]>(result);

            return HttpResult.Ok<IBinanceTick[]>(result, result.Data);
        }

        #endregion

        #region Trading Day Ticker

        /// <inheritdoc />
        public async Task<HttpResult<BinanceTradingDayTicker>> GetTradingDayTickerAsync(string symbol, string? timeZone = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings)
            {
                { "symbol", symbol }
            };
            parameters.Add("timeZone", timeZone);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/tradingDay", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinanceTradingDayTicker>(request, parameters, ct, 1).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinanceTradingDayTicker[]>> GetTradingDayTickersAsync(IEnumerable<string> symbols, string? timeZone = null, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbols", $"[{string.Join(",", symbols.Select(s => $"\"{s}\""))}]" } };
            parameters.Add("symbolStatus", symbolStatus);
            parameters.Add("timeZone", timeZone);
            var symbolCount = symbols.Count();
            var weight = Math.Min(symbolCount * 4, 50);

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/tradingDay", BinanceExchange.RateLimiter.SpotRestIp, weight);
            return await _baseClient.SendAsync<BinanceTradingDayTicker[]>(request, parameters, ct, weight).ConfigureAwait(false);
        }
        #endregion

        #region Rolling window price change ticker

        /// <inheritdoc />
        public async Task<HttpResult<IBinance24HPrice>> GetRollingWindowTickerAsync(string symbol, TimeSpan? windowSize = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };
            parameters.AddOptionalParameter("windowSize", windowSize == null ? null : GetWindowSize(windowSize.Value));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker", BinanceExchange.RateLimiter.SpotRestIp, 2);
            var result = await _baseClient.SendAsync<Binance24HPrice>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinance24HPrice>(result);

            return HttpResult.Ok<IBinance24HPrice>(result, result.Data);
        }

        /// <inheritdoc />
        public async Task<HttpResult<IBinance24HPrice[]>> GetRollingWindowTickersAsync(IEnumerable<string> symbols, TimeSpan? windowSize = null, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbols", $"[{string.Join(",", symbols.Select(s => $"\"{s}\""))}]" } };
            parameters.AddOptionalParameter("windowSize", windowSize == null ? null : GetWindowSize(windowSize.Value));
            parameters.Add("symbolStatus", symbolStatus);
            var symbolCount = symbols.Count();
            var weight = Math.Min(symbolCount * 4, 100);

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker", BinanceExchange.RateLimiter.SpotRestIp, weight);
            var result = await _baseClient.SendAsync<Binance24HPrice[]>(request, parameters, ct, weight).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<IBinance24HPrice[]>(result);

            return HttpResult.Ok<IBinance24HPrice[]>(result, result.Data);
        }

        private string GetWindowSize(TimeSpan timeSpan)
        {
            if (timeSpan.TotalHours < 1)
                return timeSpan.TotalMinutes + "m";
            else if (timeSpan.TotalHours < 24)
                return timeSpan.TotalHours + "h";
            return timeSpan.TotalDays + "d";
        }
        #endregion

        #region Symbol Price Ticker

        /// <inheritdoc />
        public async Task<HttpResult<BinancePrice>> GetPriceAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings)
            {
                { "symbol", symbol }
            };

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/price", BinanceExchange.RateLimiter.SpotRestIp, 1);
            return await _baseClient.SendAsync<BinancePrice>(request, parameters, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinancePrice[]>> GetPricesAsync(IEnumerable<string> symbols, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbols", $"[{string.Join(",", symbols.Select(s => $"\"{s}\""))}]" } };
            parameters.Add("symbolStatus", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/price", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinancePrice[]>(request, parameters, ct, 4).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinancePrice[]>> GetPricesAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbolStatus", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/price", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinancePrice[]>(request, parameters, ct, 4).ConfigureAwait(false);
        }

        #endregion

        #region Symbol Order Book Ticker

        /// <inheritdoc />
        public async Task<HttpResult<BinanceBookPrice>> GetBookPriceAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbol", symbol } };

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/bookTicker", BinanceExchange.RateLimiter.SpotRestIp, 2);
            return await _baseClient.SendAsync<BinanceBookPrice>(request, parameters, ct, 2).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinanceBookPrice[]>> GetBookPricesAsync(IEnumerable<string> symbols, SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings) { { "symbols", $"[{string.Join(",", symbols.Select(s => $"\"{s}\""))}]" } };
            parameters.Add("symbolStatus", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/bookTicker", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinanceBookPrice[]>(request, parameters, ct, 4).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public async Task<HttpResult<BinanceBookPrice[]>> GetBookPricesAsync(SymbolStatusFilter? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbolStatus", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "api/v3/ticker/bookTicker", BinanceExchange.RateLimiter.SpotRestIp, 4);
            return await _baseClient.SendAsync<BinanceBookPrice[]>(request, parameters, ct, 4).ConfigureAwait(false);
        }

        #endregion

        #region Get All Margin Assets

        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginAsset[]>> GetMarginAssetsAsync(string? asset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("asset", asset);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/allAssets", BinanceExchange.RateLimiter.SpotRestIp, 1, true);
            return await _baseClient.SendAsync<BinanceMarginAsset[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get All Margin Pairs

        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginPair[]>> GetMarginSymbolsAsync(string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/allPairs", BinanceExchange.RateLimiter.SpotRestIp, 1, true);
            return await _baseClient.SendAsync<BinanceMarginPair[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Query Margin PriceIndex
        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginPriceIndex>> GetMarginPriceIndexAsync(string symbol, CancellationToken ct = default)
        {
            symbol.ValidateNotNull(nameof(symbol));

            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings)
            {
                {"symbol", symbol}
            };

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/priceIndex", BinanceExchange.RateLimiter.SpotRestIp, 10, true);
            return await _baseClient.SendAsync<BinanceMarginPriceIndex>(request, parameters, ct).ConfigureAwait(false);
        }
        #endregion

        #region Query isolated margin symbol

        /// <inheritdoc />
        public async Task<HttpResult<BinanceIsolatedMarginSymbol[]>> GetIsolatedMarginSymbolsAsync(string? symbol = null, int? receiveWindow =
            null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("symbol", symbol);
            parameters.AddOptionalParameter("recvWindow", receiveWindow
                                                              ?.ToString(CultureInfo.InvariantCulture) ??
                                                          _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(
                                                              CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/isolated/allPairs", BinanceExchange.RateLimiter.SpotRestIp, 10, true);
            return await _baseClient.SendAsync<BinanceIsolatedMarginSymbol[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Leveraged tokens

        #region Get historical klines
        /// <inheritdoc />
        public async Task<HttpResult<BinanceBlvtKline[]>> GetLeveragedTokensHistoricalKlinesAsync(string symbol, KlineInterval interval, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, int? receiveWindow = null, CancellationToken ct = default)
        {
            limit?.ValidateIntBetween(nameof(limit), 1, 1000);

            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings)
            {
                { "symbol", symbol },
            };
            parameters.Add("interval", interval);
            parameters.AddOptionalParameter("startTime", DateTimeConverter.ConvertToMilliseconds(startTime));
            parameters.AddOptionalParameter("endTime", DateTimeConverter.ConvertToMilliseconds(endTime));
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var url = _baseClient.ClientOptions.Environment.UsdFuturesRestAddress;
            var request = _definitions.GetOrCreate(HttpMethod.Get, url!, "fapi/v1/lvtKlines", BinanceExchange.RateLimiter.FuturesRest, 1);
            return await _baseClient.SendAsync<BinanceBlvtKline[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #endregion

        #region Get Cross Margin Colleteral Ratio

        /// <inheritdoc />
        public async Task<HttpResult<BinanceCrossMarginCollateralRatio[]>> GetCrossMarginCollateralRatioAsync(int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/crossMarginCollateralRatio", BinanceExchange.RateLimiter.SpotRestIp, 100, true);
            return await _baseClient.SendAsync<BinanceCrossMarginCollateralRatio[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Future Hourly Interest Rate

        /// <inheritdoc />
        public async Task<HttpResult<BinanceFuturesInterestRate[]>> GetFutureHourlyInterestRateAsync(IEnumerable<string> assets, bool isolated, int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings)
            {
                { "assets", string.Join(",", assets) },
                { "isIsolated", isolated.ToString().ToUpper() }
            };
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/next-hourly-interest-rate", BinanceExchange.RateLimiter.SpotRestIp, 100, true);
            return await _baseClient.SendAsync<BinanceFuturesInterestRate[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Margin Delist Schedule

        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginDelistSchedule[]>> GetMarginDelistScheduleAsync(int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/delist-schedule", BinanceExchange.RateLimiter.SpotRestIp, 100, true);
            return await _baseClient.SendAsync<BinanceMarginDelistSchedule[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Margin Restricted Assets

        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginRestrictedAssets>> GetMarginRestrictedAssetsAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/restricted-asset", BinanceExchange.RateLimiter.SpotRestIp, 1);
            return await _baseClient.SendAsync<BinanceMarginRestrictedAssets>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Query Isolated Margin Tier Data

        /// <inheritdoc />
        public async Task<HttpResult<BinanceIsolatedMarginTierData[]>> GetIsolatedMarginTierDataAsync(string symbol, int? tier = null, int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("tier", tier);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/isolatedMarginTier", BinanceExchange.RateLimiter.SpotRestIp, 1, true);
            return await _baseClient.SendAsync<BinanceIsolatedMarginTierData[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Query Margin Available Inventory

        /// <inheritdoc />
        public async Task<HttpResult<BinanceMarginAvailableInventory>> GetMarginAvailableInventoryAsync(MarginInventoryType type, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("type", type);

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/available-inventory", BinanceExchange.RateLimiter.SpotRestUid, 50, true);
            return await _baseClient.SendAsync<BinanceMarginAvailableInventory>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Query Liability Coin Leverage Bracket in Cross Margin Pro Mode

        /// <inheritdoc />
        public async Task<HttpResult<BinanceCrossMarginProLiabilityCoinLeverageBracket[]>> GetLiabilityCoinLeverageBracketInCrossMarginProModeAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/margin/leverageBracket", BinanceExchange.RateLimiter.SpotRestIp, 1);
            return await _baseClient.SendAsync<BinanceCrossMarginProLiabilityCoinLeverageBracket[]>(request, null, ct).ConfigureAwait(false);
        }

        #endregion

        #region Convert

        #region Get Convert List All Pairs

        /// <inheritdoc />
        public async Task<HttpResult<BinanceConvertAssetPair[]>> GetConvertListAllPairsAsync(string? quoteAsset = null, string? baseAsset = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("fromAsset", quoteAsset);
            parameters.AddOptionalParameter("toAsset", baseAsset);

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/convert/exchangeInfo", BinanceExchange.RateLimiter.SpotRestIp, 20);
            return await _baseClient.SendAsync<BinanceConvertAssetPair[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Convert Quantity Precision Per Asset

        /// <inheritdoc />
        public async Task<HttpResult<BinanceConvertQuantityPrecisionAsset[]>> GetConvertQuantityPrecisionPerAssetAsync(long? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/convert/assetInfo", BinanceExchange.RateLimiter.SpotRestIp, 100);
            return await _baseClient.SendAsync<BinanceConvertQuantityPrecisionAsset[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #endregion

        #region Get Delist Schedule

        /// <inheritdoc />
        public async Task<HttpResult<BinanceDelistSchedule[]>> GetDelistScheduleAsync(int? receiveWindow = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.AddOptionalParameter("recvWindow", receiveWindow?.ToString(CultureInfo.InvariantCulture) ?? _baseClient.ClientOptions.ReceiveWindow.TotalMilliseconds.ToString(CultureInfo.InvariantCulture));

            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "sapi/v1/spot/delist-schedule", BinanceExchange.RateLimiter.SpotRestIp, 100, true);
            return await _baseClient.SendAsync<BinanceDelistSchedule[]>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Execution Rules

        /// <inheritdoc />
        public async Task<HttpResult<BinanceExecutionRules[]>> GetExecutionRulesAsync(string? symbol = null, SymbolStatus? status = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("status", status);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v3/executionRules", BinanceExchange.RateLimiter.SpotRestIp, 1, false);
            var result = await _baseClient.SendAsync<BinanceExecutionRulesWrapper>(request, parameters, ct, weight: symbol == null ? 40 : 2).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<BinanceExecutionRules[]>(result);

            return HttpResult.Ok<BinanceExecutionRules[]>(result, result.Data.SymbolRules);
        }

        #endregion

        #region Get Reference Price

        /// <inheritdoc />
        public async Task<HttpResult<BinanceReferencePrice>> GetReferencePriceAsync(string symbol, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v3/referencePrice", BinanceExchange.RateLimiter.SpotRestIp, 1, false);
            var result = await _baseClient.SendAsync<BinanceReferencePrice>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Reference Price Calculation

        /// <inheritdoc />
        public async Task<HttpResult<BinanceReferencePriceCalculation>> GetReferencePriceCalculationAsync(string symbol, SymbolStatus? symbolStatus = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("symbol", symbol);
            parameters.Add("status", symbolStatus);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/api/v3/referencePrice/calculation", BinanceExchange.RateLimiter.SpotRestIp, 1, false);
            var result = await _baseClient.SendAsync<BinanceReferencePriceCalculation>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion

        #region Get Asset Tags

        /// <inheritdoc />
        public async Task<HttpResult<BinanceAssetTags[]>> GetAssetTagsAsync(string? tag = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(BinanceExchange._parameterSerializationSettings);
            parameters.Add("tag", tag);
            var request = _definitions.GetOrCreate(HttpMethod.Get, _baseClient.BaseAddress, "/sapi/v1/spot/asset/tags", BinanceExchange.RateLimiter.SpotRestIp, 100, true);
            var result = await _baseClient.SendAsync<BinanceAssetTags[]>(request, parameters, ct).ConfigureAwait(false);
            return result;
        }

        #endregion
    }
}
