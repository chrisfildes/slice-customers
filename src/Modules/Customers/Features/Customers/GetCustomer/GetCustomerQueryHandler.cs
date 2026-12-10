using Customers.Domain.Customers;
using Customers.Features.Customers.Shared;
using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.GetCustomer;

internal sealed class GetCustomerQueryHandler(CustomersDbContext dbContext)
    : IQueryHandler<GetCustomerQuery, CustomerResponse>
{
    public async Task<Result<CustomerResponse>> Handle(GetCustomerQuery query, CancellationToken stopToken)
    {
        var customer = await dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == query.CustomerId, stopToken);

        return customer is null
            ? Result.Failure<CustomerResponse>(CustomerErrors.NotFound(query.CustomerId))
            : Result.Success(customer.ToResponse());
    }
}
