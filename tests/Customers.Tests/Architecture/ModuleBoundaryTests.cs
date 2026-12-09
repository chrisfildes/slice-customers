using System.Reflection;

namespace Customers.Tests.Architecture;

public class ModuleBoundaryTests
{
    // A module may reference the Contracts projects of other modules, never the modules
    [Fact]
    public void Customers_DoesNotReferenceAnotherModule()
    {
        var modules = typeof(CustomersModule).Assembly
            .GetReferencedAssemblies()
            .Where(name => Assembly.Load(name).GetType($"{name.Name}.{name.Name}Module") is not null)
            .Select(name => name.Name);

        Assert.Empty(modules);
    }
}
