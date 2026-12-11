using Binance.Net.Enums;
using Binance.Net.Objects.Internal;
using Binance.Net.Objects.Models.Spot;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;

namespace Binance.Net.UnitTests
{
    [TestFixture]
    public class TradeRulesTests
    {
        private const string Symbol = "ETHUSDT";

        [Test]
        public void NotionalFilter_LimitOrder_BelowMinNotional_Should_Fail()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: false)),
                TradeRulesBehaviour.ThrowError,
                quantity: 1,
                price: 5,
                type: SpotOrderType.Limit);

            Assert.That(result.Passed, Is.False);
            Assert.That(result.ErrorParameter, Is.EqualTo("quantity"));
        }

        [Test]
        public void NotionalFilter_LimitOrder_AboveMinNotional_Should_Pass()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: false)),
                TradeRulesBehaviour.ThrowError,
                quantity: 3,
                price: 5,
                type: SpotOrderType.Limit);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.Quantity, Is.EqualTo(3));
            Assert.That(result.Price, Is.EqualTo(5));
        }

        [Test]
        public void NotionalFilter_LimitOrder_BelowMinNotional_AutoComply_Should_ClampQuantity()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: false), LotSizeFilter(stepSize: 0.001m)),
                TradeRulesBehaviour.AutoComply,
                quantity: 1,
                price: 3,
                type: SpotOrderType.Limit);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.Quantity, Is.EqualTo(3.334m));
        }

        [Test]
        public void NotionalFilter_MarketOrder_BelowMinNotional_NotAppliedToMarket_Should_Pass()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: false)),
                TradeRulesBehaviour.ThrowError,
                quoteQuantity: 5,
                type: SpotOrderType.Market);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.QuoteQuantity, Is.EqualTo(5));
        }

        [Test]
        public void NotionalFilter_MarketOrder_BelowMinNotional_AppliedToMarket_Should_Fail()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: true)),
                TradeRulesBehaviour.ThrowError,
                quoteQuantity: 5,
                type: SpotOrderType.Market);

            Assert.That(result.Passed, Is.False);
            Assert.That(result.ErrorParameter, Is.EqualTo("quoteQuantity"));
        }

        [Test]
        public void NotionalFilter_MarketOrder_BelowMinNotional_AppliedToMarket_AutoComply_Should_AdjustQuoteQuantity()
        {
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: true)),
                TradeRulesBehaviour.AutoComply,
                quoteQuantity: 5,
                type: SpotOrderType.Market);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.QuoteQuantity, Is.EqualTo(10));
        }

        [Test]
        public void NotionalFilter_MarketOrder_QuantityWithoutPrice_Should_Pass()
        {
            // The notional of a market order by quantity depends on the average trade price, which isn't known client-side
            var result = Validate(
                CreateExchangeInfo(NotionalFilter(minNotional: 10, applyMinToMarket: true)),
                TradeRulesBehaviour.ThrowError,
                quantity: 1,
                type: SpotOrderType.Market);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.Quantity, Is.EqualTo(1));
        }

        [Test]
        public void MinNotionalFilter_Should_TakePrecedence_OverNotionalFilter()
        {
            var result = Validate(
                CreateExchangeInfo(MinNotionalFilter(minNotional: 100), NotionalFilter(minNotional: 10, applyMinToMarket: false)),
                TradeRulesBehaviour.ThrowError,
                quantity: 10,
                price: 5,
                type: SpotOrderType.Limit);

            Assert.That(result.Passed, Is.False);
            Assert.That(result.ErrorParameter, Is.EqualTo("quantity"));
            Assert.That(result.ErrorMessage, Does.Contain("MinNotional filter failed"));
        }

        [Test]
        public void MinNotionalFilter_MarketOrder_BelowMinNotional_Should_Still_Fail()
        {
            // The legacy MIN_NOTIONAL filter is applied to market orders regardless of the applyToMarket flag
            var result = Validate(
                CreateExchangeInfo(MinNotionalFilter(minNotional: 10, applyToMarket: false)),
                TradeRulesBehaviour.ThrowError,
                quoteQuantity: 5,
                type: SpotOrderType.Market);

            Assert.That(result.Passed, Is.False);
            Assert.That(result.ErrorParameter, Is.EqualTo("quoteQuantity"));
        }

        [Test]
        public void WithoutNotionalFilters_BelowOrderValue_Should_Pass()
        {
            var result = Validate(
                CreateExchangeInfo(),
                TradeRulesBehaviour.ThrowError,
                quantity: 1,
                price: 5,
                type: SpotOrderType.Limit);

            Assert.That(result.Passed, Is.True);
            Assert.That(result.Quantity, Is.EqualTo(1));
        }

        private static BinanceTradeRuleResult Validate(
            BinanceExchangeInfo exchangeInfo,
            TradeRulesBehaviour behaviour,
            decimal? quantity = null,
            decimal? quoteQuantity = null,
            decimal? price = null,
            decimal? stopPrice = null,
            SpotOrderType? type = null)
        {
            return BinanceHelpers.ValidateTradeRules(NullLogger.Instance, behaviour, exchangeInfo, Symbol, quantity, quoteQuantity, price, stopPrice, type);
        }

        private static BinanceExchangeInfo CreateExchangeInfo(params BinanceSymbolFilter[] filters)
        {
            return new BinanceExchangeInfo
            {
                Symbols = new[]
                {
                    new BinanceSymbol
                    {
                        Name = Symbol,
                        OrderTypes = new[] { SpotOrderType.Limit, SpotOrderType.Market },
                        Filters = filters
                    }
                }
            };
        }

        private static BinanceSymbolNotionalFilter NotionalFilter(decimal minNotional, bool applyMinToMarket)
        {
            return new BinanceSymbolNotionalFilter
            {
                FilterType = SymbolFilterType.Notional,
                MinNotional = minNotional,
                MaxNotional = 100000,
                ApplyMinToMarketOrders = applyMinToMarket,
                ApplyMaxToMarketOrders = false,
                AveragePriceMinutes = 5
            };
        }

        private static BinanceSymbolMinNotionalFilter MinNotionalFilter(decimal minNotional, bool applyToMarket = true)
        {
            return new BinanceSymbolMinNotionalFilter
            {
                FilterType = SymbolFilterType.MinNotional,
                MinNotional = minNotional,
                ApplyToMarketOrders = applyToMarket,
                AveragePriceMinutes = 5
            };
        }

        private static BinanceSymbolLotSizeFilter LotSizeFilter(decimal stepSize)
        {
            return new BinanceSymbolLotSizeFilter
            {
                FilterType = SymbolFilterType.LotSize,
                MinQuantity = 0.001m,
                MaxQuantity = 1000,
                StepSize = stepSize
            };
        }
    }
}
