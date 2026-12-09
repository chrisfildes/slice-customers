using Customers.Domain.Customers;
using Customers.Features.Customers.DeleteCustomer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.DeleteCustomer;

public class DeleteCustomerEndpointTests
{
    private readonly ICommandHandler<DeleteCustomerCommand> _handler = Substitute.For<ICommandHandler<DeleteCustomerCommand>>();

    [Fact]
    public async Task DeleteCustomer_WhenHandlerSucceeds_Returns204()
    {
        _handler.Handle(new DeleteCustomerCommand(7), Arg.Any<CancellationToken>()).Returns(Result.Success());

        var response = await DeleteCustomerEndpoint.DeleteCustomer(7, _handler, TestContext.Current.CancellationToken);

        Assert.IsType<NoContent>(response);
    }

    [Fact]
    public async Task DeleteCustomer_WhenCustomerDoesNotExist_Returns404()
    {
        _handler.Handle(Arg.Any<DeleteCustomerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure(CustomerErrors.NotFound(7)));

        var response = await DeleteCustomerEndpoint.DeleteCustomer(7, _handler, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(response).StatusCode);
    }
}
