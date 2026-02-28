using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Application.Abstractions.Repositories
{
    public interface IAccountRepository
    {
        public Task<Account> Create(Account account, CancellationToken cancellationToken);
    }
}