using FluentValidation;

namespace TechnicalTest.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty().WithMessage("Name is obligatory.");

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is obligatory.")
            .EmailAddress().WithMessage("Email must be a valid email address.");
    }
}