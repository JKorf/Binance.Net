using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using Binance.Net.Objects.Models;
using System.Text.Json;
using Binance.Net.Objects.Models.Spot.Socket;
using Binance.Net.Objects.Models.Spot.Margin;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;

namespace Binance.Net.Clients.MessageHandlers
{
    internal class BinanceSocketSpotMessageHandler : JsonSocketMessageHandler
    {
        private static readonly HashSet<string?> _userEvents = new HashSet<string?>
        {
            "outboundAccountPosition",
            "balanceUpdate",
            "executionReport",
            "listStatus",
            "listenKeyExpired",
            "eventStreamTerminated",
            "externalLockUpdate",
            "serverShutdown",
            "marginLevelChange",
            "liabilityChange"
        };

        public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(BinanceExchange._serializerContext);

        public BinanceSocketSpotMessageHandler()
        {
            // Stream == listen key
            AddTopicMapping<BinanceCombinedStream<BinanceStreamPositionsUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceStreamBalanceUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceStreamOrderUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceStreamOrderList>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceStreamEvent>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceStreamBalanceLockUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceMarginCallUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceCombinedStream<BinanceLiabilityUpdate>>(x => x.Stream);
            AddTopicMapping<BinanceWebsocketApiWrapper>(x => x.SubscriptionId.ToString());
        }

        protected override MessageTypeDefinition[] TypeEvaluators { get; } = [

            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("e") { Depth = 2 }.WithFilterConstraint(_userEvents),
                ],
                TypeIdentifierCallback = x => x.FieldValue("e")!,
            },

            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("stream"),
                ],
                TypeIdentifierCallback = x => x.FieldValue("stream")!,
            },

            new MessageTypeDefinition {
                ForceIfFound = true,
                Fields = [
                    new PropertyFieldReference("id"),
                ],
                TypeIdentifierCallback = x => x.FieldValue("id")!,
            }
        ];
    }
}
