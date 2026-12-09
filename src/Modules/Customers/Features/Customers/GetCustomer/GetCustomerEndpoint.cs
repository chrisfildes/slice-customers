using Customers.Features.Customers.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.GetCustomer;

internal sealed class GetCustomerEndpoint : IEndpoint
{
    public const string RouteName = "GetCustomer";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet($"{FeatureConstants.FeatureBaseUrl}/{{customerId:long}}", GetCustomer)
            .WithName(RouteName)
            .WithTags(FeaturesConstants.ModuleTag)
            .WithSummary("Get a customer by ID")
            .WithDescription("Returns a single customer for the specified CustomerId.")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
            .RequireAuthorization();
    }

    public static async Task<IResult> GetCustomer(
        [FromRoute] long customerId,
        IQueryHandler<GetCustomerQuery, CustomerResponse> handler,
        CancellationToken stopToken)
    {
        var result = await handler.Handle(new GetCustomerQuery(customerId), stopToken);

        return result.Match(dto => Results.Ok(dto),
                            r => ApiResults.Problem(r));
    }
}
