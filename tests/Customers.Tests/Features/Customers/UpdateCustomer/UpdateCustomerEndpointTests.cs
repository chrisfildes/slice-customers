using Customers.Domain.Customers;
using Customers.Features.Customers.UpdateCustomer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.UpdateCustomer;

public class UpdateCustomerEndpointTests
{
    private readonly ICommandHandler<UpdateCustomerCommand> _handler = Substitute.For<ICommandHandler<UpdateCustomerCommand>>();

    private static readonly UpdateCustomerEndpoint.UpdateCustomerRequest Request = new("Ada King", "ada.king@example.com");

    [Fact]
    public async Task UpdateCustomer_WhenHandlerSucceeds_Returns204()
    {
        _handler.Handle(new UpdateCustomerCommand(7, "Ada King", "ada.king@example.com"), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var response = await UpdateCustomerEndpoint.UpdateCustomer(7, Request, _handler, TestContext.Current.CancellationToken);

        Assert.IsType<NoContent>(response);
    }

    [Fact]
    public async Task UpdateCustomer_WhenCustomerDoesNotExist_Returns404()
    {
        _handler.Handle(Arg.Any<UpdateCustomerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure(CustomerErrors.NotFound(7)));

        var response = await UpdateCustomerEndpoint.UpdateCustomer(7, Request, _handler, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status404NotFound, Assert.IsType<ProblemHttpResult>(response).StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_WhenEmailBelongsToAnotherCustomer_Returns409()
    {
        _handler.Handle(Arg.Any<UpdateCustomerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure(CustomerErrors.EmailAlreadyExists("ada.king@example.com")));

        var response = await UpdateCustomerEndpoint.UpdateCustomer(7, Request, _handler, TestContext.Current.CancellationToken);

        Assert.Equal(StatusCodes.Status409Conflict, Assert.IsType<ProblemHttpResult>(response).StatusCode);
    }
}
