using MediatR;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest.Application.Orders.Commands.CreateOrder;

namespace TechnicalTest.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        try
        {
            var orderId = await _mediator.Send(command);
            
            return Created($"/api/v1/orders/{orderId}", new { Message = "Orden procesada exitosamente", OrderId = orderId });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Error = ex.Message });
        }
    }
}