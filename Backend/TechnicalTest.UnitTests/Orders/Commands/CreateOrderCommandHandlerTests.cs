using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TechnicalTest.Application.Common.Interfaces;
using TechnicalTest.Application.Orders.Commands.CreateOrder;
using TechnicalTest.Domain;

namespace TechnicalTest.UnitTests.Orders.Commands;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IPaymentService> _paymentServiceMock;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _contextMock = new Mock<IApplicationDbContext>();
        _paymentServiceMock = new Mock<IPaymentService>();
        
        _handler = new CreateOrderCommandHandler(_contextMock.Object, _paymentServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateOrder_WhenProductExistsAndPaymentIsSuccessful()
    {
        var command = new CreateOrderCommand(CustomerId: 1, ProductId: 1, Quantity: 2);
        var product = new Product { Id = 1, Price = 500, Stock = 10 };

        var productDbSetMock = new Mock<DbSet<Product>>();
        productDbSetMock.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var orderDbSetMock = new Mock<DbSet<Order>>();
        var eventLogDbSetMock = new Mock<DbSet<EventLog>>();

        _contextMock.Setup(c => c.Products).Returns(productDbSetMock.Object);
        _contextMock.Setup(c => c.Orders).Returns(orderDbSetMock.Object);
        _contextMock.Setup(c => c.EventLogs).Returns(eventLogDbSetMock.Object);

        _paymentServiceMock.Setup(p => p.ProcessPaymentAsync(command.CustomerId, 1000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(true, "TXN-123", "Pago Aprobado"));

        var result = await _handler.Handle(command, CancellationToken.None);

        _contextMock.Verify(c => c.Orders.Add(It.IsAny<Order>()), Times.Once);
        _contextMock.Verify(c => c.EventLogs.Add(It.IsAny<EventLog>()), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        
        product.Stock.Should().Be(8);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenPaymentFails()
    {
        var command = new CreateOrderCommand(CustomerId: 1, ProductId: 1, Quantity: 2);
        var product = new Product { Id = 1, Price = 500, Stock = 10 };

        var productDbSetMock = new Mock<DbSet<Product>>();
        productDbSetMock.Setup(x => x.FindAsync(It.IsAny<object[]>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _contextMock.Setup(c => c.Products).Returns(productDbSetMock.Object);

        _paymentServiceMock.Setup(p => p.ProcessPaymentAsync(command.CustomerId, 1000, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PaymentResult(false, "TXN-ERR", "Not enough funds"));

        Func<Task> action = async () => await _handler.Handle(command, CancellationToken.None);

        await action.Should().ThrowAsync<Exception>().WithMessage("Payment failed");
        
        _contextMock.Verify(c => c.Orders.Add(It.IsAny<Order>()), Times.Never);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}