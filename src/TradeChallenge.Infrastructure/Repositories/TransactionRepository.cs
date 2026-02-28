using TradeChallenge.Application.Abstractions.Repositories;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Domain.Events;
using TradeChallenge.Domain.Exceptions;
using TradeChallenge.Infrastructure.Abstractions;
using TradeChallenge.Infrastructure.DbContexts;

namespace TradeChallenge.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly PostgresDbContext _db;

        public TransactionRepository(IDbFactory dbFactory)
        {
            var db = dbFactory.TryGetRelationalDb<PostgresDbContext>();

            if(db is null)
                throw new DatabaseContextUnavailableException(nameof(PostgresDbContext));

            _db = db;
        }

        public async Task<TransactionCreatedEvent> Create(TransactionCreatedEvent createdEvent, CancellationToken cancellationToken)
        {
            await using var dbtransaction = await _db.Database.BeginTransactionAsync();

            try
            {
                await _db.Transactions.AddAsync(createdEvent.GetPayload(), cancellationToken);
                await _db.SaveChangesAsync();

                await _db.Outboxes.AddAsync(createdEvent, cancellationToken);
                await _db.SaveChangesAsync();

                await dbtransaction.CommitAsync();
            }
            catch
            {
                await dbtransaction.RollbackAsync();
            }

            return createdEvent;
        }

        public Task<TransactionAuthorizedEvent> Authorize(TransactionAuthorizedEvent authorizedEvent, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<TransactionSettledEvent> Settle(TransactionSettledEvent settledEvent, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<Transaction> Pending(Transaction transaction, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<Transaction> Reject(Transaction transaction, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}