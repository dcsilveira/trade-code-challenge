using Confluent.Kafka;

namespace TradeChallenge.Infrastructure.Messaging.Settings
{
    public class ConsumerSettings
    {
        public required string BootstrapServers { get; set; }
        public required string Topic { get; set; }
        public required string GroupId { get; set; }
        public AutoOffsetReset AutoOffsetReset { get; set; } = AutoOffsetReset.Earliest;
    }
}