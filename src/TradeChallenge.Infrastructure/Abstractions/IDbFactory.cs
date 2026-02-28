namespace TradeChallenge.Infrastructure.Abstractions
{
    public interface IDbFactory
    {
        public TContext? TryGetRelationalDb<TContext>();
        public TContext? TryGetDocumentDb<TContext>();
    }
}