namespace TradeChallenge.Application.Abstractions
{
    public interface IProducer
    {
        Task ProduceAsync<TEvent>(TEvent message, Guid correlationId, CancellationToken cancellationToken);
    }
}