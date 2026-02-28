using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Commands.Transactions;
using TradeChallenge.Domain.Entities;

namespace TradeChallenge.API.Endpoints
{
    public static class TransactionEndpoints
    {
        public static void MapTransactionEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/transactions");

            group.MapPost("/", async (CreateTransactionCommand command, ICommandHandler<CreateTransactionCommand, Transaction> handler, CancellationToken cancellationToken) =>
            {
                var transaction = await handler.Handle(command, cancellationToken);

                return Results.Accepted(value: transaction);
            });
        }
    }
}