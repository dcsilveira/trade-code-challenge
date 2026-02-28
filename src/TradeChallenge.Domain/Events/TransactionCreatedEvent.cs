using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Domain.Events
{
    public class TransactionCreatedEvent : Outbox<Transaction>
    {
        public TransactionCreatedEvent(Transaction transaction) 
            : base(Enums.EventType.TransactionCreated, transaction)
        {
            
        }
    }
}