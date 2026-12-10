using Customers.Domain.Customers;
using Customers.Features.Customers.SearchCustomers;
using Customers.Tests.Features.Shared;

namespace Customers.Tests.Features.Customers.SearchCustomers;

public class SearchCustomersQueryHandlerTests : BaseCommandAndQueryTests
{
    private async Task AddCustomersAsync()
    {
        _dbContext.Customers.AddRange(
            Customer.Create("Grace Hopper", "grace@example.com", Now),
            Customer.Create("Ada Lovelace", "ada@example.com", Now),
            Customer.Create("Alan Turing", "alan@sample.org", Now));
        await _dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task Handle_WhenNoTerm_ReturnsAllCustomersOrderedByName()
    {
        await AddCustomersAsync();

        var result = await new SearchCustomersQueryHandler(_dbContext).Handle(
            new SearchCustomersQuery(), TestContext.Current.CancellationToken);

        Assert.Equal(["Ada Lovelace", "Alan Turing", "Grace Hopper"], result.Value.Items.Select(c => c.Name));
        Assert.Equal(3, result.Value.TotalCount);
    }

    [Fact]
    public async Task Handle_WhenTermMatchesNameOrEmail_ReturnsMatches()
    {
        await AddCustomersAsync();

        var result = await new SearchCustomersQueryHandler(_dbContext).Handle(
            new SearchCustomersQuery("example"), TestContext.Current.CancellationToken);

        Assert.Equal(["Ada Lovelace", "Grace Hopper"], result.Value.Items.Select(c => c.Name));
    }

    [Fact]
    public async Task Handle_WhenPageSizeIsSmallerThanCount_ReturnsRequestedPage()
    {
        await AddCustomersAsync();

        var result = await new SearchCustomersQueryHandler(_dbContext).Handle(
            new SearchCustomersQuery(PageIndex: 1, PageSize: 2), TestContext.Current.CancellationToken);

        Assert.Equal(["Grace Hopper"], result.Value.Items.Select(c => c.Name));
        Assert.Equal(2, result.Value.PageCount);
    }
}
