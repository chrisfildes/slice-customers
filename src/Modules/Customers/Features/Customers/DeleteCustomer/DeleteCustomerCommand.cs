using Sharpwork.Common.Messaging;

namespace Customers.Features.Customers.DeleteCustomer;

internal sealed record DeleteCustomerCommand(long CustomerId) : ICommand;
