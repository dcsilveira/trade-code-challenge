namespace TradeChallenge.Application.Abstractions
{
    public interface IEventHandler<in TEvent>
    {
        Task Handle(TEvent message, Guid correlationId, CancellationToken cancellationToken);
    }
}