using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Abstractions.Repositories;
using TradeChallenge.Application.Commands.Transactions;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Domain.Enums;
using TradeChallenge.Domain.Events;

namespace TradeChallenge.Application.Transactions.Commands
{
    public class CreateTransactionCommandHandler : ICommandHandler<CreateTransactionCommand, TransactionCreatedEvent>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IProducer _producer;

        public CreateTransactionCommandHandler(ITransactionRepository transactionRepository, IProducer producer)
        {
            _transactionRepository = transactionRepository;
            _producer = producer;
        }

        public async Task<TransactionCreatedEvent> Handle(CreateTransactionCommand command, CancellationToken cancellationToken)
        {
            var transaction = new Transaction
            {
                AccountId = command.AccountId,
                Type = command.Type,
                Amount = command.Amount
            };

            var createdEvent = new TransactionCreatedEvent(transaction);

            var result = await _transactionRepository.Create(createdEvent, cancellationToken);

            var correlationId = Guid.NewGuid();
            await _producer.ProduceAsync(createdEvent, correlationId, cancellationToken);

            return result;
        }
    }
}