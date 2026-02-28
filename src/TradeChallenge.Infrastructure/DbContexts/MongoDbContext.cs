using Microsoft.Extensions.Options;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Infrastructure.Abstractions;
using TradeChallenge.Infrastructure.DbContexts.Settings;

namespace TradeChallenge.Infrastructure.DbContexts
{
    public class MongoDbContext : IDocumentDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IOptions<MongoSettings> settings)
        {
            var connectionString = settings.Value.ConnectionString;
            var mongoUrl = new MongoUrl(connectionString);
            var client = new MongoClient(mongoUrl);
            _database = client.GetDatabase(mongoUrl.DatabaseName);

            ConfigureNamings();
            ConfigureMappings();
        }

        public IMongoCollection<AccountStatement> AccountStatements => _database.GetCollection<AccountStatement>("account_statement");

        private static void ConfigureNamings()
        {
            var conventionPack = new ConventionPack
            {
                new CamelCaseElementNameConvention(),
                new EnumRepresentationConvention(MongoDB.Bson.BsonType.String)
            };

            ConventionRegistry.Register("Namings", conventionPack, t => true);
        }

        private static void ConfigureMappings()
        {
            if (!BsonClassMap.IsClassMapRegistered(typeof(Transaction)))
            {
                BsonClassMap.RegisterClassMap<Transaction>(cm =>
                {
                    cm.AutoMap();

                    cm.MapMember(i => i.Id).SetElementName("transacionId");
                    cm.MapMember(i => i.CreatedAt).SetElementName("date");

                    cm.UnmapMember(i => i.AccountId);
                    cm.UnmapMember(i => i.UpdatedAt);
                });
            }
        }
    }
}