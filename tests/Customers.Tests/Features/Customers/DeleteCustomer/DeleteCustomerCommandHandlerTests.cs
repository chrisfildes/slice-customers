using Customers.Domain.Customers;
using Customers.Features.Customers.DeleteCustomer;
using Customers.Tests.Features.Shared;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.DeleteCustomer;

public class DeleteCustomerCommandHandlerTests : BaseCommandAndQueryTests
{
    [Fact]
    public async Task Handle_WhenCustomerExists_RemovesCustomer()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now);
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await new DeleteCustomerCommandHandler(_dbContext).Handle(
            new DeleteCustomerCommand(customer.Id), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.False(await _dbContext.Customers.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Handle_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await new DeleteCustomerCommandHandler(_dbContext).Handle(
            new DeleteCustomerCommand(99), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
