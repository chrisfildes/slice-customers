using Microsoft.EntityFrameworkCore;

namespace Customers.Infrastructure.Database;

internal sealed class CustomersDbContext(DbContextOptions<CustomersDbContext> options) : DbContext(options)
{
    public const string Schema = "Customers";

    public const string ConnectionStringName = "CustomersDb";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
    }
}
