using TradeChallenge.Domain.Enums;

namespace TradeChallenge.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; private set; }
        public required Guid AccountId { get; set; }
        public required decimal Amount { get; set; }
        public required TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; }
        public DateTimeOffset CreatedAt { get; private set; }
        public DateTimeOffset UpdatedAt { get; set; }

        public Transaction()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTimeOffset.Now;
            Status = TransactionStatus.Created;
        }
    }
}