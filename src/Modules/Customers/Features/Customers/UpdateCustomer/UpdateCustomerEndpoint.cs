using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.UpdateCustomer;

internal sealed class UpdateCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut($"{FeatureConstants.FeatureBaseUrl}/{{customerId:long}}", UpdateCustomer)
            .WithName("UpdateCustomer")
            .WithTags(FeaturesConstants.ModuleTag)
            .WithSummary("Update a customer")
            .WithDescription("Changes a customer's name and email. The email must not belong to another customer.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
            .RequireAuthorization();
    }

    public static async Task<IResult> UpdateCustomer(
        [FromRoute] long customerId,
        UpdateCustomerRequest request,
        ICommandHandler<UpdateCustomerCommand> handler,
        CancellationToken stopToken)
    {
        var result = await handler.Handle(new UpdateCustomerCommand(customerId, request.Name, request.Email), stopToken);

        return result.Match(Results.NoContent,
                            r => ApiResults.Problem(r));
    }

    internal sealed record UpdateCustomerRequest(string Name, string Email);
}
