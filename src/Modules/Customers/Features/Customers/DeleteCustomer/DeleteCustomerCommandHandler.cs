using Customers.Domain.Customers;
using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Persistence;
using Sharpwork.Common.Results;

namespace Customers.Features.Customers.DeleteCustomer;

internal sealed class DeleteCustomerCommandHandler(CustomersDbContext dbContext)
    : ICommandHandler<DeleteCustomerCommand>
{
    public async Task<Result> Handle(DeleteCustomerCommand command, CancellationToken stopToken)
    {
        var customer = await dbContext.Customers
            .SingleOrDefaultAsync(c => c.Id == command.CustomerId, stopToken);

        if (customer is null)
            return Result.Failure(CustomerErrors.NotFound(command.CustomerId));

        dbContext.Customers.Remove(customer);

        return await dbContext.SaveChangesWithResultAsync(stopToken);
    }
}
