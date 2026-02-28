namespace TradeChallenge.Application.Accounts.Commands
{
    public class CreateAccountCommand
    {
        public required string HolderName { get; set; }
        public int InitialBalance { get; set; }
    }
}