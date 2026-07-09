using MediatR;

namespace TechnicalTest.Application.Orders.Queries.GetOrderById;

public record OrderResponse(int Id, int CustomerId, decimal Total, string Status, DateTime CreatedAt);

public record GetOrderByIdQuery(int OrderId) : IRequest<OrderResponse?>;