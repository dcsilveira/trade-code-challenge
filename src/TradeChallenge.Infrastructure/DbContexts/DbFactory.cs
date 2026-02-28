using Microsoft.Extensions.DependencyInjection;
using TradeChallenge.Infrastructure.Abstractions;

namespace TradeChallenge.Infrastructure.DbContexts
{
    public class DbFactory : IDbFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IDocumentDbContext _documentDb;

        public DbFactory(IServiceProvider serviceProvider, IDocumentDbContext documentDb)
        {
            _serviceProvider = serviceProvider;
            _documentDb = documentDb;
        }

        public TContext? TryGetDocumentDb<TContext>()
        {
            // thread-safe
            return (TContext)_documentDb;
        }

        public TContext? TryGetRelationalDb<TContext>()
        {
            // not thread-safe
            var scope = _serviceProvider.CreateScope();
            return (TContext)scope.ServiceProvider.GetRequiredService<IRelationalDbContext>();
        }
    }
}