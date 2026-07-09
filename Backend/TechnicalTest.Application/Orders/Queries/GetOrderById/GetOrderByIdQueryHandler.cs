using MediatR;
using TechnicalTest.Application.Common.Interfaces;

namespace TechnicalTest.Application.Orders.Queries.GetOrderById;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse?>
{
    private readonly IApplicationDbContext _context;

    public GetOrderByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponse?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.FindAsync(new object[] { request.OrderId }, cancellationToken);
        
        if (order == null)
            return null;

        return new OrderResponse(order.Id, order.CustomerId, order.Total, order.Status, order.CreatedAt);
    }
}