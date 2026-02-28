using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Abstractions.Repositories;
using TradeChallenge.Domain.Entities;

namespace TradeChallenge.Application.Accounts.Commands
{
    public class CreateAccountCommandHandler : ICommandHandler<CreateAccountCommand, Account>
    {
        private readonly IAccountRepository _accountRepository;

        public CreateAccountCommandHandler(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<Account> Handle(CreateAccountCommand command, CancellationToken cancellationToken)
        {
            var account = new Account(command.HolderName, command.InitialBalance);

            account = await _accountRepository.Create(account, cancellationToken);

            return account;
        }
    }
}