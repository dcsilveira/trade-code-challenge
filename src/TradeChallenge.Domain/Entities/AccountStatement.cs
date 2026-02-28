namespace TradeChallenge.Domain.Entities
{
    public class AccountStatement
    {
        public Guid AccountId { get; set; }
        public decimal CurrentBalance { get; set; }
        public List<Transaction> Transactions { get; set; }
        public DateTimeOffset LastUpdated { get; set; }

        public AccountStatement()
        {
            Transactions = new List<Transaction>();
        }
    }
}