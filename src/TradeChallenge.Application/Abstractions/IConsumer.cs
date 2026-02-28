namespace TradeChallenge.Application.Abstractions
{
    public interface IConsumer
    {
        Task ConsumeAsync<TEvent>(IEventHandler<TEvent> handler, CancellationToken cancellationToken);
    }
}