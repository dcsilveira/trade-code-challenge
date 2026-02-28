using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using TradeChallenge.Application.Abstractions;
using TradeChallenge.Infrastructure.Messaging.Settings;

namespace TradeChallenge.Infrastructure.Messaging
{
    public class KafkaProducer : IProducer
{
    private readonly IProducer<Null, string> _producer;
    private readonly ProducerSettings _settings;

    public KafkaProducer(IOptions<ProducerSettings> options)
    {
        _settings = options.Value;

        var config = new ProducerConfig
        {
            BootstrapServers = _settings.BootstrapServers
        };

        _producer = new ProducerBuilder<Null, string>(config).Build();
    }

    public async Task ProduceAsync<TEvent>(TEvent message, Guid correlationId, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(message);

        var kafkaMessage = new Message<Null, string>
        {
            Value = json,
            Headers = new Headers
            {
                { MessagingConstants.CORRELATION_ID, System.Text.Encoding.UTF8.GetBytes(correlationId.ToString()) }
            }
        };

        await _producer.ProduceAsync(_settings.Topic, kafkaMessage, cancellationToken);
    }
}

}