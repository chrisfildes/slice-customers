using Customers.Features.Customers.Shared;
using Sharpwork.Common.Messaging;

namespace Customers.Features.Customers.GetCustomer;

internal sealed record GetCustomerQuery(long CustomerId) : IQuery<CustomerResponse>;
