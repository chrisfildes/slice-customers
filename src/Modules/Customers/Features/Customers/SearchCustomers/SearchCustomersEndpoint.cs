using Customers.Features.Customers.Shared;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Pagination;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.SearchCustomers;

internal sealed class SearchCustomersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet(FeatureConstants.FeatureBaseUrl, SearchCustomers)
            .WithName("SearchCustomers")
            .WithTags(FeaturesConstants.ModuleTag)
            .WithSummary("Search customers")
            .WithDescription("Returns a zero-based page of customers ordered by name. The optional term matches part of the name or email.")
            .Produces<PagedResponse<CustomerResponse>>(StatusCodes.Status200OK)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .RequireAuthorization();
    }

    public static async Task<IResult> SearchCustomers(
        [AsParameters] SearchCustomersQuery query,
        IQueryHandler<SearchCustomersQuery, PagedResponse<CustomerResponse>> handler,
        CancellationToken stopToken)
    {
        var result = await handler.Handle(query, stopToken);

        return result.Match(dto => Results.Ok(dto),
                            r => ApiResults.Problem(r));
    }
}
