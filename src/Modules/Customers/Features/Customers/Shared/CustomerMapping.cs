using Customers.Domain.Customers;

namespace Customers.Features.Customers.Shared;

internal static class CustomerMapping
{
    public static CustomerResponse ToResponse(this Customer customer) =>
        new(customer.Id, customer.Name, customer.Email, customer.CreatedAtUtc, customer.UpdatedAtUtc);
}
