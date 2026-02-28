using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Accounts.Commands;
using TradeChallenge.Domain.Entities;

namespace TradeChallenge.API.Endpoints
{
    public static class AccountEndpoints
    {
        public static void MapAccountEndpoints(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/accounts");

            group.MapPost("/", async (CreateAccountCommand command, ICommandHandler<CreateAccountCommand, Account> handler, CancellationToken cancellationToken) =>
            {
                var account = await handler.Handle(command, cancellationToken);

                return Results.Created($"/accounts/{account.Id}", account);
            });
        }
    }
}