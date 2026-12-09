using Sharpwork.Common.Messaging;

namespace Customers.Features.Customers.CreateCustomer;

internal sealed record CreateCustomerCommand(string Name, string Email) : ICommand<long>;
