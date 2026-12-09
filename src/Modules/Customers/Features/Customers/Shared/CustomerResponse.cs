namespace Customers.Features.Customers.Shared;

internal sealed record CustomerResponse(
    long CustomerId,
    string Name,
    string Email,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
