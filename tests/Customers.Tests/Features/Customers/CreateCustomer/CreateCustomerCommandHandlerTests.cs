using Customers.Domain.Customers;
using Customers.Features.Customers.CreateCustomer;
using Customers.Tests.Features.Shared;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.CreateCustomer;

public class CreateCustomerCommandHandlerTests : BaseCommandAndQueryTests
{
    private CreateCustomerCommandHandler CreateHandler() => new(_dbContext, _currentDateTime);

    [Fact]
    public async Task Handle_WhenEmailIsNew_StoresCustomerAndReturnsId()
    {
        var result = await CreateHandler().Handle(
            new CreateCustomerCommand("Ada Lovelace", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = await _dbContext.Customers.SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal(result.Value, stored.Id);
        Assert.Equal("Ada Lovelace", stored.Name);
        Assert.Equal("ada@example.com", stored.Email);
        Assert.Equal(Now, stored.CreatedAtUtc);
    }

    [Fact]
    public async Task Handle_WhenEmailAlreadyExists_ReturnsConflict()
    {
        _dbContext.Customers.Add(Customer.Create("Ada Lovelace", "ada@example.com", Now));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await CreateHandler().Handle(
            new CreateCustomerCommand("Another Ada", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.Equal(1, await _dbContext.Customers.CountAsync(TestContext.Current.CancellationToken));
    }
}
