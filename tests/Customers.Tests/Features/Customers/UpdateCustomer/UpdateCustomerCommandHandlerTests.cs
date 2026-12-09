using Customers.Domain.Customers;
using Customers.Features.Customers.UpdateCustomer;
using Customers.Tests.Features.Shared;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.UpdateCustomer;

public class UpdateCustomerCommandHandlerTests : BaseCommandAndQueryTests
{
    private UpdateCustomerCommandHandler CreateHandler() => new(_dbContext, _currentDateTime);

    private async Task<Customer> AddCustomerAsync(string name, string email)
    {
        var customer = Customer.Create(name, email, Now.AddDays(-1));
        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        return customer;
    }

    [Fact]
    public async Task Handle_WhenCustomerExists_StoresNewNameAndEmail()
    {
        var customer = await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        var result = await CreateHandler().Handle(
            new UpdateCustomerCommand(customer.Id, "Ada King", "ada.king@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
        var stored = await _dbContext.Customers.AsNoTracking().SingleAsync(TestContext.Current.CancellationToken);
        Assert.Equal("Ada King", stored.Name);
        Assert.Equal("ada.king@example.com", stored.Email);
        Assert.Equal(Now, stored.UpdatedAtUtc);
    }

    [Fact]
    public async Task Handle_WhenEmailIsUnchanged_Succeeds()
    {
        var customer = await AddCustomerAsync("Ada Lovelace", "ada@example.com");

        var result = await CreateHandler().Handle(
            new UpdateCustomerCommand(customer.Id, "Ada King", "ada@example.com"), TestContext.Current.CancellationToken);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenEmailBelongsToAnotherCustomer_ReturnsConflict()
    {
        var customer = await AddCustomerAsync("Ada Lovelace", "ada@example.com");
        await AddCustomerAsync("Grace Hopper", "grace@example.com");

        var result = await CreateHandler().Handle(
            new UpdateCustomerCommand(customer.Id, "Ada Lovelace", "grace@example.com"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task Handle_WhenCustomerDoesNotExist_ReturnsNotFound()
    {
        var result = await CreateHandler().Handle(
            new UpdateCustomerCommand(99, "Ada King", "ada.king@example.com"), TestContext.Current.CancellationToken);

        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }
}
