using Sharpwork.Common.Results;

namespace Customers.Domain.Customers;

internal static class CustomerErrors
{
    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict($"Customers.{nameof(Customer)}{nameof(EmailAlreadyExists)}", $"A customer with email '{email}' already exists");
}
