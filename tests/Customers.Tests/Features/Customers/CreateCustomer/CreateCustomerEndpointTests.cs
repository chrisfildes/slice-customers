using Customers.Domain.Customers;
using Customers.Features.Customers.CreateCustomer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using NSubstitute;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Tests.Features.Customers.CreateCustomer;

public class CreateCustomerEndpointTests
{
    private readonly ICommandHandler<CreateCustomerCommand, long> _handler =
        Substitute.For<ICommandHandler<CreateCustomerCommand, long>>();

    [Fact]
    public async Task CreateCustomer_WhenHandlerSucceeds_Returns201()
    {
        _handler.Handle(Arg.Any<CreateCustomerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(42L));

        var response = await CreateCustomerEndpoint.CreateCustomer(
            new CreateCustomerEndpoint.CreateCustomerRequest("Ada Lovelace", "ada@example.com"),
            _handler,
            TestContext.Current.CancellationToken);

        var created = Assert.IsAssignableFrom<IStatusCodeHttpResult>(response);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        await _handler.Received(1).Handle(
            new CreateCustomerCommand("Ada Lovelace", "ada@example.com"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateCustomer_WhenEmailAlreadyExists_Returns409()
    {
        _handler.Handle(Arg.Any<CreateCustomerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<long>(CustomerErrors.EmailAlreadyExists("ada@example.com")));

        var response = await CreateCustomerEndpoint.CreateCustomer(
            new CreateCustomerEndpoint.CreateCustomerRequest("Ada Lovelace", "ada@example.com"),
            _handler,
            TestContext.Current.CancellationToken);

        var problem = Assert.IsType<ProblemHttpResult>(response);
        Assert.Equal(StatusCodes.Status409Conflict, problem.StatusCode);
    }
}
