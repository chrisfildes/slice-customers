using Customers.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Customers.Infrastructure.Database;

internal sealed class CustomersDbContext(DbContextOptions<CustomersDbContext> options) : DbContext(options)
{
    public const string Schema = "Customers";

    public const string ConnectionStringName = "CustomersDb";

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
    }
}
