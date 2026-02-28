using System.Text;
using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Options;
using TradeChallenge.Application.Abstractions;
using TradeChallenge.Infrastructure.Messaging.Settings;

namespace TradeChallenge.Infrastructure.Messaging
{
    public class KafkaConsumer : IConsumer
    {
        private readonly IConsumer<Null, string> _consumer;

        public KafkaConsumer(IOptions<ConsumerSettings> settings)
        {
            var settingsValue = settings.Value;

            var config = new ConsumerConfig
            {
                BootstrapServers = settingsValue.BootstrapServers,
                GroupId = settingsValue.GroupId,
                AutoOffsetReset = settingsValue.AutoOffsetReset,
                EnableAutoCommit = true
            };

            _consumer = new ConsumerBuilder<Null, string>(config).Build();
            _consumer.Subscribe(settingsValue.Topic);
        }

        public async Task ConsumeAsync<TEvent>(IEventHandler<TEvent> handler, CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var consumer = _consumer.Consume(cancellationToken);

                    var message = JsonSerializer.Deserialize<TEvent>(consumer.Message.Value);

                    Guid correlationId = Guid.Empty;
                    var headerBytes = consumer.Message.Headers.GetLastBytes(MessagingConstants.CORRELATION_ID);
                    if (headerBytes != null)
                    {
                        var headerString = Encoding.UTF8.GetString(headerBytes);
                        Guid.TryParse(headerString, out correlationId);
                    }

                    await handler.Handle(message!, correlationId, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
                _consumer.Close();
            }
        }
    }
}