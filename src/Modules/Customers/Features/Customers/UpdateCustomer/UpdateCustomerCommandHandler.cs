using Customers.Domain.Customers;
using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Persistence;
using Sharpwork.Common.Results;
using Sharpwork.Common.Time;

namespace Customers.Features.Customers.UpdateCustomer;

internal sealed class UpdateCustomerCommandHandler(
    CustomersDbContext dbContext,
    ICurrentDateTimeService currentDateTimeService)
    : ICommandHandler<UpdateCustomerCommand>
{
    public async Task<Result> Handle(UpdateCustomerCommand command, CancellationToken stopToken)
    {
        var customer = await dbContext.Customers
            .SingleOrDefaultAsync(c => c.Id == command.CustomerId, stopToken);

        if (customer is null)
            return Result.Failure(CustomerErrors.NotFound(command.CustomerId));

        if (await dbContext.Customers.AnyAsync(c => c.Email == command.Email && c.Id != command.CustomerId, stopToken))
            return Result.Failure(CustomerErrors.EmailAlreadyExists(command.Email));

        customer.Update(command.Name, command.Email, currentDateTimeService.UtcNow);

        var saved = await dbContext.SaveChangesWithResultAsync(stopToken);

        if (saved.IsFailure)
        {
            // The unique constraint catches a concurrent change to the same email
            return Result.Failure(saved.Error == DbErrors.DuplicateKey
                ? CustomerErrors.EmailAlreadyExists(command.Email)
                : saved.Error);
        }

        return Result.Success();
    }
}
