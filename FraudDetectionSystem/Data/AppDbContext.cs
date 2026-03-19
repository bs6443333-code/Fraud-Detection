// Data/AppDbContext.cs
// The DbContext is the bridge between C# and the SQL Server database.
// Entity Framework Core uses this class to create tables and run queries.

using Microsoft.EntityFrameworkCore;
using FraudDetectionSystem.Models;

namespace FraudDetectionSystem.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor: receives database options from Program.cs
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // This property maps to the "Transactions" table in SQL Server.
        // DbSet<T> lets us query, add, update, delete rows using C# code.
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set decimal precision so money values like $99,999.99 save correctly.
            // Without this, SQL Server may truncate decimal values.
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);
        }
    }
}
