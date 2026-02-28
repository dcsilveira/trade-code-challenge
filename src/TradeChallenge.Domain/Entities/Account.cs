using System.ComponentModel.DataAnnotations;

namespace TradeChallenge.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; }
        public string HolderName { get; set; }
        public decimal Balance { get; set; }
        public int Version { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public Account()
        {
            Id = Guid.NewGuid();
            HolderName = string.Empty;
            Balance = 0;
            Version = 0;
            CreatedAt = DateTimeOffset.Now;
        }

        public Account(string holderName, decimal balance = 0) : this()
        {
            HolderName = holderName;
            Balance = balance;
        }
    }
}