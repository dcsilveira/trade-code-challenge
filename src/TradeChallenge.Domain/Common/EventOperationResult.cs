using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Domain.Common
{
    public class EventOperationResult<TEntity>
    {
        public required TEntity Entity { get; set; }
        public required Outbox EventOutbox { get; set; }
    }
}