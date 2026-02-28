using TradeChallenge.Domain.Enums;

namespace TradeChallenge.Application.Commands.Transactions
{
    public class CreateTransactionCommand
    {
        public required Guid AccountId { get; set; }
        public required decimal Amount { get; set; }
        public required TransactionType Type { get; set; }
    }
}