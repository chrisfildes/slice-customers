using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.DeleteCustomer;

internal sealed class DeleteCustomerEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete($"{FeatureConstants.FeatureBaseUrl}/{{customerId:long}}", DeleteCustomer)
            .WithName("DeleteCustomer")
            .WithTags(FeaturesConstants.ModuleTag)
            .WithSummary("Delete a customer")
            .WithDescription("Deletes a customer by CustomerId.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .RequireAuthorization();
    }

    public static async Task<IResult> DeleteCustomer(
        [FromRoute] long customerId,
        ICommandHandler<DeleteCustomerCommand> handler,
        CancellationToken stopToken)
    {
        var result = await handler.Handle(new DeleteCustomerCommand(customerId), stopToken);

        return result.Match(Results.NoContent,
                            r => ApiResults.Problem(r));
    }
}
