using TradeChallenge.Domain.Common;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Domain.Events;

namespace TradeChallenge.Application.Abstractions.Repositories
{
    public interface ITransactionRepository
    {
        public Task<TransactionCreatedEvent> Create(TransactionCreatedEvent createdEvent, CancellationToken cancellationToken);

        public Task<TransactionAuthorizedEvent> Authorize(TransactionAuthorizedEvent authorizedEvent, CancellationToken cancellationToken);

        public Task<TransactionSettledEvent> Settle(TransactionSettledEvent settledEvent, CancellationToken cancellationToken);

        public Task<Transaction> Pending(Transaction transaction, CancellationToken cancellationToken);

        public Task<Transaction> Reject(Transaction transaction, CancellationToken cancellationToken);
    }
}