using System.Diagnostics.CodeAnalysis;
using Customers.Infrastructure.Registration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sharpwork.Common;

namespace Customers;

[ExcludeFromCodeCoverage]
public static class CustomersModule
{
    public static IServiceCollection AddCustomersModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddInfrastructure(configuration)
            .AddVerticalSlice(AssemblyReference.Assembly);

        return services;
    }
}
