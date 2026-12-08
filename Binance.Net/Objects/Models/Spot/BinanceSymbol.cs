using Binance.Net.Converters;
using Binance.Net.Enums;

namespace Binance.Net.Objects.Models.Spot
{
    /// <summary>
    /// Symbol info
    /// </summary>
    [SerializationModel]
    public record BinanceSymbol
    {
        /// <summary>
        /// ["<c>symbol</c>"] The symbol
        /// </summary>
        [JsonPropertyName("symbol")]
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>status</c>"] The status of the symbol
        /// </summary>
        [JsonPropertyName("status")]
        public SymbolStatus Status { get; set; }
        /// <summary>
        /// ["<c>baseAsset</c>"] The base asset
        /// </summary>
        [JsonPropertyName("baseAsset")]
        public string BaseAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>baseAssetPrecision</c>"] The precision of the base asset
        /// </summary>
        [JsonPropertyName("baseAssetPrecision")]
        public int BaseAssetPrecision { get; set; }
        /// <summary>
        /// ["<c>quoteAsset</c>"] The quote asset
        /// </summary>
        [JsonPropertyName("quoteAsset")]
        public string QuoteAsset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>quotePrecision</c>"] The precision of the quote asset
        /// </summary>
        [JsonPropertyName("quotePrecision")]
        public int QuoteAssetPrecision { get; set; }

        /// <summary>
        /// ["<c>orderTypes</c>"] Allowed order types
        /// </summary>
        [JsonPropertyName("orderTypes")]
        public SpotOrderType[] OrderTypes { get; set; } = Array.Empty<SpotOrderType>();
        /// <summary>
        /// ["<c>icebergAllowed</c>"] Iceberg orders allowed
        /// </summary>
        [JsonPropertyName("icebergAllowed")]
        public bool IcebergAllowed { get; set; }
        /// <summary>
        /// ["<c>cancelReplaceAllowed</c>"] Cancel replace allowed
        /// </summary>
        [JsonPropertyName("cancelReplaceAllowed")]
        public bool CancelReplaceAllowed { get; set; }
        /// <summary>
        /// ["<c>allowAmend</c>"] Whether order amendments are allowed.
        /// </summary>
        [JsonPropertyName("allowAmend")]
        public bool AllowAmend { get; set; }
        /// <summary>
        /// ["<c>isSpotTradingAllowed</c>"] Spot trading orders allowed
        /// </summary>
        [JsonPropertyName("isSpotTradingAllowed")]
        public bool IsSpotTradingAllowed { get; set; }
        /// <summary>
        /// ["<c>allowTrailingStop</c>"] Trailing stop orders are allowed
        /// </summary>
        [JsonPropertyName("allowTrailingStop")]
        public bool AllowTrailingStop { get; set; }
        /// <summary>
        /// ["<c>isMarginTradingAllowed</c>"] Margin trading orders allowed
        /// </summary>
        [JsonPropertyName("isMarginTradingAllowed")]
        public bool IsMarginTradingAllowed { get; set; }
        /// <summary>
        /// ["<c>ocoAllowed</c>"] If OCO(One Cancels Other) orders are allowed
        /// </summary>
        [JsonPropertyName("ocoAllowed")]
        public bool OCOAllowed { get; set; }
        /// <summary>
        /// ["<c>otoAllowed</c>"] If OTO(One Triggers Other) orders are allowed
        /// </summary>
        [JsonPropertyName("otoAllowed")]
        public bool OTOAllowed { get; set; }
        /// <summary>
        /// ["<c>opoAllowed</c>"] If OPO(One Pays Other) orders are allowed
        /// </summary>
        [JsonPropertyName("opoAllowed")]
        public bool OPOAllowed { get; set; }
        /// <summary>
        /// ["<c>amendAllowed</c>"] Amend allowed
        /// </summary>
        [JsonPropertyName("amendAllowed")]
        public bool AmendAllowed { get; set; }
        /// <summary>
        /// ["<c>quoteOrderQtyMarketAllowed</c>"] Whether or not it is allowed to specify the quantity of a market order in the quote asset
        /// </summary>
        [JsonPropertyName("quoteOrderQtyMarketAllowed")]
        public bool QuoteOrderQuantityMarketAllowed { get; set; }
        /// <summary>
        /// ["<c>pegInstructionsAllowed</c>"] Peg instructions allowed
        /// </summary>
        [JsonPropertyName("pegInstructionsAllowed")]
        public bool PegInstructionsAllowed { get; set; }
        /// <summary>
        /// ["<c>baseCommissionPrecision</c>"] The precision of the base asset fee
        /// </summary>
        [JsonPropertyName("baseCommissionPrecision")]
        public int BaseFeePrecision { get; set; }
        /// <summary>
        /// ["<c>quoteCommissionPrecision</c>"] The precision of the quote asset fee
        /// </summary>
        [JsonPropertyName("quoteCommissionPrecision")]
        public int QuoteFeePrecision { get; set; }
        /// <summary>
        /// ["<c>marketQuoteNotionalLimitAllowed</c>"] Market quote notional limit allowed
        /// </summary>
        [JsonPropertyName("marketQuoteNotionalLimitAllowed")]
        public bool MarketQuoteNotionalLimitAllowed { get; set; }
        /// <summary>
        /// ["<c>limitQuoteNotionalLimitAllowed</c>"] Limit quote notional limit allowed
        /// </summary>
        [JsonPropertyName("limitQuoteNotionalLimitAllowed")]
        public bool LimitQuoteNotionalLimitAllowed { get; set; }
        /// <summary>
        /// ["<c>permissions</c>"] Permissions types
        /// </summary>
        [JsonPropertyName("permissions")]
        public PermissionType[] Permissions { get; set; } = Array.Empty<PermissionType>();
        /// <summary>
        /// ["<c>permissionSets</c>"] Permission sets
        /// </summary>
        [JsonPropertyName("permissionSets"), JsonConverter(typeof(AccountTypeConverterImp<PermissionType[][]>))]
        public PermissionType[][] PermissionSets { get; set; } = Array.Empty<PermissionType[]>();

        /// <summary>
        /// ["<c>filters</c>"] Filters for orders on this symbol.
        /// </summary>
        [JsonPropertyName("filters")]
        public BinanceSymbolFilter[] Filters { get; set; } = Array.Empty<BinanceSymbolFilter>();
        /// <summary>
        /// ["<c>defaultSelfTradePreventionMode</c>"] Default self trade prevention
        /// </summary>
        [JsonPropertyName("defaultSelfTradePreventionMode")]
        public SelfTradePreventionMode DefaultSelfTradePreventionMode { get; set; }
        /// <summary>
        /// ["<c>allowedSelfTradePreventionModes</c>"] Allowed self trade prevention modes
        /// </summary>
        [JsonPropertyName("allowedSelfTradePreventionModes")]
        public SelfTradePreventionMode[] AllowedSelfTradePreventionModes { get; set; } = Array.Empty<SelfTradePreventionMode>();

        /// <summary>
        /// Filter for max amount of iceberg parts for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolIcebergPartsFilter? IceBergPartsFilter => Filters.OfType<BinanceSymbolIcebergPartsFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for max accuracy of the quantity for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolLotSizeFilter? LotSizeFilter => Filters.OfType<BinanceSymbolLotSizeFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for max accuracy of the quantity for this symbol, specifically for market orders
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolMarketLotSizeFilter? MarketLotSizeFilter => Filters.OfType<BinanceSymbolMarketLotSizeFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for max number of orders for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolMaxOrdersFilter? MaxOrdersFilter => Filters.OfType<BinanceSymbolMaxOrdersFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for max algorithmic orders for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolMaxAlgorithmicOrdersFilter? MaxAlgorithmicOrdersFilter => Filters.OfType<BinanceSymbolMaxAlgorithmicOrdersFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the minimal quote quantity of an order for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolMinNotionalFilter? MinNotionalFilter => Filters.OfType<BinanceSymbolMinNotionalFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the minimal quote quantity of an order for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolNotionalFilter? NotionalFilter => Filters.OfType<BinanceSymbolNotionalFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the max accuracy of the price for this symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolPriceFilter? PriceFilter => Filters.OfType<BinanceSymbolPriceFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the maximum deviation of the price
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolPercentPriceFilter? PricePercentFilter => Filters.OfType<BinanceSymbolPercentPriceFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the maximum deviation of the price per side
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolPercentPriceBySideFilter? PricePercentByPriceFilter => Filters.OfType<BinanceSymbolPercentPriceBySideFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the maximum position on a symbol
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolMaxPositionFilter? MaxPositionFilter => Filters.OfType<BinanceSymbolMaxPositionFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the trailing delta values
        /// </summary>
        [JsonIgnore]
        public BinanceSymbolTrailingDeltaFilter? TrailingDeltaFilter => Filters.OfType<BinanceSymbolTrailingDeltaFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the max number of edits per order
        /// </summary>
        [JsonIgnore]
        public BinanceMaxNumberOfOrderAmendsFilter? MaxOrderEditsFilter => Filters.OfType<BinanceMaxNumberOfOrderAmendsFilter>().FirstOrDefault();
        /// <summary>
        /// Filter for the max order lists
        /// </summary>
        [JsonIgnore]
        public BinanceMaxNumberOfOrderListsFilter? MaxOrderListsFilter => Filters.OfType<BinanceMaxNumberOfOrderListsFilter>().FirstOrDefault();
    }
}

