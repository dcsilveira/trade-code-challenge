using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TradeChallenge.Domain.Entities;
using TradeChallenge.Infrastructure.Abstractions;
using TradeChallenge.Infrastructure.DbContexts.Settings;

namespace TradeChallenge.Infrastructure.DbContexts
{
    public class PostgresDbContext : DbContext, IRelationalDbContext
    {
        private readonly PostgresSettings _settings;

        public PostgresDbContext(IOptions<PostgresSettings> settings)
        {
            _settings = settings.Value;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = _settings.ConnectionString;
            optionsBuilder.UseNpgsql(connectionString);   
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Outbox>()
                .Property(o => o.EventType)
                .HasConversion<string>();

            modelBuilder.Entity<Outbox>()
                .Property(u => u.Payload)
                .HasColumnType("jsonb");

            modelBuilder.Entity<Transaction>()
                .Property(o => o.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Transaction>()
                .Property(o => o.Type)
                .HasConversion<string>();
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Outbox> Outboxes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}