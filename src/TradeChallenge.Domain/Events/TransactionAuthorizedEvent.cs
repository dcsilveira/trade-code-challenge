using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Domain.Events
{
    public class TransactionAuthorizedEvent : Outbox<Transaction>
    {
        public TransactionAuthorizedEvent(Transaction transaction) 
            : base(Enums.EventType.TransactionAuthorized, transaction)
        {
            
        }
    }
}