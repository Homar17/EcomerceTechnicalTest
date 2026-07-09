using FluentValidation;

namespace TechnicalTest.Application.Orders.Commands.CreateOrder;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .GreaterThan(0).WithMessage("El CustomerId debe ser mayor que cero.");

        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("El ProductId debe ser mayor que cero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("La cantidad debe ser mayor que cero.");
    }
}