using Customers.Domain.Customers;
using FluentValidation;

namespace Customers.Features.Customers.CreateCustomer;

internal sealed class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(Customer.NameMaxLength);

        RuleFor(c => c.Email)
            .NotEmpty()
            .MaximumLength(Customer.EmailMaxLength)
            .EmailAddress();
    }
}
