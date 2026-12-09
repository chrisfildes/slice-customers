using Customers.Infrastructure.Database;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sharpwork.Common.Configuration;
using Sharpwork.Common.Persistence;

namespace Customers.Infrastructure.Registration;

internal static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddJsonOptions();

        services.AddDatabase<CustomersDbContext>(configuration, CustomersDbContext.ConnectionStringName);

        return services;
    }
}
