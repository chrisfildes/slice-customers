using Customers.Domain.Customers;
using Customers.Features.Customers.GetCustomer;
using Customers.Tests.Features.Shared;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.GetCustomer;

public class GetCustomerQueryHandlerTests : BaseCommandAndQueryTests
{
    [Fact]
    public async Task Handle_WhenCustomerExists_ReturnsCustomer()
    {
        var customer = Customer.Create("Ada Lovelace", "ada@example.com", Now);
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);

        var result = await new GetCustomerQueryHandler(_dbContext).Handle(
            new GetCustomerQuery(customer.Id), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(customer.Id, result.Value.CustomerId);
        Assert.Equal("ada@example.com", result.Value.Email);
    }

    [Fact]
    public async Task Handle_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await new GetCustomerQueryHandler(_dbContext).Handle(
            new GetCustomerQuery(99), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
