using Customers.Domain.Customers;
using Customers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.Persistence;
using Sharpwork.Common.Results;
using Sharpwork.Common.Time;

namespace Customers.Features.Customers.CreateCustomer;

internal sealed class CreateCustomerCommandHandler(
    CustomersDbContext dbContext,
    ICurrentDateTimeService currentDateTimeService)
    : ICommandHandler<CreateCustomerCommand, long>
{
    public async Task<Result<long>> Handle(CreateCustomerCommand command, CancellationToken stopToken)
    {
        if (await dbContext.Customers.AnyAsync(c => c.Email == command.Email, stopToken))
            return Result.Failure<long>(CustomerErrors.EmailAlreadyExists(command.Email));

        var customer = Customer.Create(command.Name, command.Email, currentDateTimeService.UtcNow);

        dbContext.Customers.Add(customer);

        var saved = await dbContext.SaveChangesWithResultAsync(stopToken);

        if (saved.IsFailure)
        {
            // The unique constraint catches a concurrent create
            return Result.Failure<long>(saved.Error == DbErrors.DuplicateKey
                ? CustomerErrors.EmailAlreadyExists(command.Email)
                : saved.Error);
        }

        return Result.Success(customer.Id);
    }
}
