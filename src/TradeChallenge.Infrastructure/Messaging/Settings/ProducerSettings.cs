namespace TradeChallenge.Infrastructure.Messaging.Settings
{
    public class ProducerSettings
    {
        public required string BootstrapServers { get; set; }
        public required string Topic { get; set; }
    }
}