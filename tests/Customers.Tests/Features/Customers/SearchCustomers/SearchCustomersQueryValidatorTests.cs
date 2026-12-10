using Customers.Features.Customers.SearchCustomers;

namespace Customers.Tests.Features.Customers.SearchCustomers;

public class SearchCustomersQueryValidatorTests
{
    private readonly SearchCustomersQueryValidator _validator = new();

    [Fact]
    public void Validate_WhenQueryHasDefaults_Passes()
    {
        Assert.True(_validator.Validate(new SearchCustomersQuery()).IsValid);
    }

    [Fact]
    public void Validate_WhenTermIsAtMaxLength_Passes()
    {
        Assert.True(_validator.Validate(new SearchCustomersQuery(new string('a', SearchCustomersQueryValidator.TermMaxLength))).IsValid);
    }

    [Fact]
    public void Validate_WhenTermIsTooLong_Fails()
    {
        Assert.False(_validator.Validate(new SearchCustomersQuery(new string('a', SearchCustomersQueryValidator.TermMaxLength + 1))).IsValid);
    }

    [Fact]
    public void Validate_WhenPageIndexIsNegative_Fails()
    {
        Assert.False(_validator.Validate(new SearchCustomersQuery(PageIndex: -1)).IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(SearchCustomersQueryValidator.MaxPageSize + 1)]
    public void Validate_WhenPageSizeIsOutOfRange_Fails(int pageSize)
    {
        Assert.False(_validator.Validate(new SearchCustomersQuery(PageSize: pageSize)).IsValid);
    }
}
