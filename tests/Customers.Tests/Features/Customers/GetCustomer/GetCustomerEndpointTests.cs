using Customers.Domain.Customers;
using Customers.Features.Customers.GetCustomer;
using Customers.Features.Customers.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.GetCustomer;

public class GetCustomerEndpointTests
{
    private readonly IQueryHandler<GetCustomerQuery, CustomerResponse> _handler =
        Substitute.For<IQueryHandler<GetCustomerQuery, CustomerResponse>>();

    [Fact]
    public async Task GetCustomer_WhenCustomerExists_Returns200()
    {
        var customer = new CustomerResponse(7, "Ada Lovelace", "ada@example.com", DateTime.UtcNow, DateTime.UtcNow);
        _handler.Handle(new GetCustomerQuery(7), Arg.Any<CancellationToken>()).Returns(Result.Success(customer));

        var response = await GetCustomerEndpoint.GetCustomer(7, _handler, TestContext.Current.CancellationToken);

        Assert.Equal(customer, Assert.IsType<Ok<CustomerResponse>>(response).Value);
    }

    [Fact]
    public async Task GetCustomer_WhenCustomerDoesNotExist_Returns404()
    {
        _handler.Handle(Arg.Any<GetCustomerQuery>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<CustomerResponse>(CustomerErrors.NotFound(7)));

        var response = await GetCustomerEndpoint.GetCustomer(7, _handler, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(response).StatusCode);
    }
}
