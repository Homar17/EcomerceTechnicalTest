using MediatR;

namespace TechnicalTest.Application.Orders.Commands.CreateOrder;

public record CreateOrderCommand(int CustomerId, int ProductId, int Quantity) : IRequest<int>;