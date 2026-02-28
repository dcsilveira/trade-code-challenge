using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Domain.Events
{
    public class TransactionSettledEvent : Outbox<Transaction>
    {
        public TransactionSettledEvent(Transaction transaction) 
            : base(Enums.EventType.TransactionSettled, transaction)
        {
            
        }
    }
}