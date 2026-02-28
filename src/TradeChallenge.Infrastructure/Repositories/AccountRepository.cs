using TradeChallenge.Application.Abstractions.Repositories;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Domain.Exceptions;
using TradeChallenge.Infrastructure.Abstractions;
using TradeChallenge.Infrastructure.DbContexts;

namespace TradeChallenge.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly PostgresDbContext _db;

        public AccountRepository(IDbFactory dbFactory)
        {
            var db = dbFactory.TryGetRelationalDb<PostgresDbContext>();

            if(db is null)
                throw new DatabaseContextUnavailableException(nameof(PostgresDbContext));

            _db = db;
        }

        public async Task<Account> Create(Account account, CancellationToken cancellationToken)
        {
            await _db.Accounts.AddAsync(account, cancellationToken);
            await _db.SaveChangesAsync();

            return account;
        }
    }
}