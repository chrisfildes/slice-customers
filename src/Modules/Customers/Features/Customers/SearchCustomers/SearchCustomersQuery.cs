using Customers.Features.Customers.Shared;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Pagination;

namespace Customers.Features.Customers.SearchCustomers;

// Term is optional: with no term, the query returns every customer, a page at a time
internal sealed record SearchCustomersQuery(string? Term = null, int PageIndex = 0, int PageSize = 10)
    : PagedRequest(PageIndex, PageSize), IQuery<PagedResponse<CustomerResponse>>;
