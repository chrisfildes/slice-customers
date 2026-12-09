using Customers.Features.Customers.Shared;
using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Pagination;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.SearchCustomers;

internal sealed class SearchCustomersQueryHandler(CustomersDbContext dbContext)
    : IQueryHandler<SearchCustomersQuery, PagedResponse<CustomerResponse>>
{
    public async Task<Result<PagedResponse<CustomerResponse>>> Handle(SearchCustomersQuery query, CancellationToken stopToken)
    {
        var customers = dbContext.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Term))
            customers = customers.Where(c => c.Name.Contains(query.Term) || c.Email.Contains(query.Term));

        var ordered = customers
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id);

        var pagingResult = await ordered.CountWithPagesAsync(query.PageSize, stopToken);

        var items = await ordered
            .Paginate(query.PageIndex, query.PageSize)
            .ToListAsync(stopToken);

        return Result.Success(new PagedResponse<CustomerResponse>(
            items.ConvertAll(c => c.ToResponse()),
            query.PageIndex,
            query.PageSize,
            pagingResult.TotalCount,
            pagingResult.PageCount));
    }
}
