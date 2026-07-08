using MediatR;
using TechnicalTest.Application.Common.Interfaces;
using TechnicalTest.Domain;

namespace TechnicalTest.Application.Orders.Commands.CreateOrder;


public class CreateOrderCommandHandler: IRequestHandler<CreateOrderCommand,int>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentService _paymentService;

    public CreateOrderCommandHandler(IApplicationDbContext context, IPaymentService paymentService)
    {
        _context = context;
        _paymentService = paymentService;
    }
    public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FindAsync(new object[] { request.ProductId }, cancellationToken);
        if (product == null)
        {
            throw new Exception("Product not found");
        }
        if (product.Stock < request.Quantity)
        {
            throw new Exception("Not enough stock");
        }
        decimal totalAmount = product.Price * request.Quantity;
        var paymentResult = await _paymentService.ProcessPaymentAsync(request.CustomerId, totalAmount, cancellationToken);

        if (!paymentResult.IsSuccess)
        {
            throw new Exception($"Payment failed");
        }

        var order = new Order
        {
            CustomerId = request.CustomerId,
            Total = totalAmount
        };
        _context.Orders.Add(order);
        product.Stock -= request.Quantity;
        _context.EventLogs.Add(new EventLog
        {
            EventType = "OrderCreated",
        });
        await _context.SaveChangesAsync(cancellationToken);
        return order.Id;
    }
}