namespace TradeChallenge.Infrastructure.DbContexts.Settings
{
    public abstract class DbSettings
    {
        public required string ConnectionString { get; set; }
    }
}