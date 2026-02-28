using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TradeChallenge.Application.Abstractions;
using TradeChallenge.Application.Abstractions.Repositories;
using TradeChallenge.Infrastructure.Abstractions;
using TradeChallenge.Infrastructure.DbContexts;
using TradeChallenge.Infrastructure.DbContexts.Settings;
using TradeChallenge.Infrastructure.Messaging;
using TradeChallenge.Infrastructure.Messaging.Settings;
using TradeChallenge.Infrastructure.Repositories;

namespace TradeChallenge.Infrastructure.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static void ConfigureMongo(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoSettings>(configuration.GetSection("Mongo"));

            services.AddSingleton<IDocumentDbContext, MongoDbContext>();
        }

        public static void ConfigurePostgres(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<PostgresSettings>(configuration.GetSection("Postgres"));

            services.AddDbContext<IRelationalDbContext, PostgresDbContext>();

            services.AddSingleton<IAccountRepository, AccountRepository>();
            services.AddSingleton<ITransactionRepository, TransactionRepository>();
        }

        public static void ConfigureDb(this IServiceCollection services)
        {
            services.AddSingleton<IDbFactory, DbFactory>();
        }

        public static void ConfigureKafkaProducer(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ProducerSettings>(configuration.GetSection("KafkaProducer"));

            services.AddSingleton<IProducer, KafkaProducer>();
        }

        public static void ConfigureKafkaConsumer(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ConsumerSettings>(configuration.GetSection("KafkaConsumer"));

            services.AddSingleton<IConsumer, KafkaConsumer>();
        }
    }
}