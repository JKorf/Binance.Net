namespace Binance.Net.Objects.Models.Spot.Margin
{
    /// <summary>
    /// Liability update, pushed on the margin user data stream (v2) for cross margin accounts only
    /// </summary>
    public record BinanceLiabilityUpdate : BinanceStreamEvent
    {
        /// <summary>
        /// Listen key
        /// </summary>
        [JsonIgnore]
        public string ListenKey { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>t</c>"] Liability update type: BORROW, REPAY, INTEREST or DEBT_CHANGE
        /// </summary>
        [JsonPropertyName("t")]
        public string UpdateType { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>L</c>"] The assets whose liability changed
        /// </summary>
        [JsonPropertyName("L")]
        public BinanceLiabilityUpdateAsset[] Liabilities { get; set; } = [];
    }

    /// <summary>
    /// An asset's liability after the update
    /// </summary>
    public record BinanceLiabilityUpdateAsset
    {
        /// <summary>
        /// ["<c>a</c>"] Asset
        /// </summary>
        [JsonPropertyName("a")]
        public string Asset { get; set; } = string.Empty;
        /// <summary>
        /// ["<c>p</c>"] Principal quantity
        /// </summary>
        [JsonPropertyName("p")]
        public decimal Principal { get; set; }
        /// <summary>
        /// ["<c>i</c>"] Interest quantity
        /// </summary>
        [JsonPropertyName("i")]
        public decimal Interest { get; set; }
    }
}
