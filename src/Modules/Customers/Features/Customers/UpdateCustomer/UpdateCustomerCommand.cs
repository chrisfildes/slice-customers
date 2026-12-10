using Sharpwork.Common.Messaging;

namespace Customers.Features.Customers.UpdateCustomer;

internal sealed record UpdateCustomerCommand(long CustomerId, string Name, string Email) : ICommand;
