using Customers.Features.Customers.GetCustomer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.CreateCustomer;

internal sealed class CreateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost(FeatureConstants.FeatureBaseUrl, CreateCustomer)
            .WithName("CreateCustomer")
            .WithTags(FeaturesConstants.ModuleTag)
            .WithSummary("Create a customer")
            .WithDescription("Creates a customer. The email must be unique.")
            .Produces(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .RequireAuthorization();
    }

    public static async Task<IResult> CreateCustomer(
        CreateCustomerRequest request,
        ICommandHandler<CreateCustomerCommand, long> handler,
        CancellationToken stopToken)
    {
        var result = await handler.Handle(new CreateCustomerCommand(request.Name, request.Email), stopToken);

        return result.Match(id => Results.CreatedAtRoute(GetCustomerEndpoint.RouteName, new { customerId = id }, new { id }),
                            r => ApiResults.Problem(r));
    }

    internal sealed record CreateCustomerRequest(string Name, string Email);
}
