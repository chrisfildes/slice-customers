using Customers.Domain.Customers;
using FluentValidation;

namespace Customers.Features.Customers.UpdateCustomer;

internal sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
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
