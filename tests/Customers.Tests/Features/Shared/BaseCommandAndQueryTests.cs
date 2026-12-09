using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Sharpwork.Common.Identity;
using Sharpwork.Common.Time;

namespace Customers.Tests.Features.Shared;

public abstract class BaseCommandAndQueryTests
{
    protected static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private protected readonly CustomersDbContext _dbContext;
    protected readonly ICurrentUserService _currentUser;
    protected readonly ICurrentDateTimeService _currentDateTime;

    protected BaseCommandAndQueryTests()
    {
        var services = new ServiceCollection();
        services.AddDbContext<CustomersDbContext>(options =>
            options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid())
                .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

        _dbContext = services.BuildServiceProvider().GetRequiredService<CustomersDbContext>();

        _currentUser = Substitute.For<ICurrentUserService>();
        _currentUser.Username.Returns("testuser@email.com");
        _currentUser.UserId.Returns("user-999");

        _currentDateTime = Substitute.For<ICurrentDateTimeService>();
        _currentDateTime.UtcNow.Returns(Now);
    }
}
