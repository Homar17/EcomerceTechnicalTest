using MediatR;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest.Application.Orders.Commands.CreateOrder;
using TechnicalTest.Application.Orders.Queries.GetOrderById;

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
        var orderId = await _mediator.Send(command);
        
        return Created($"/api/v1/orders/{orderId}", new { Message = "Orden procesada exitosamente", OrderId = orderId });
    }
    
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrder(int id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));
        
        if (result == null)
        {
            return NotFound(new { Error = "La orden especificada no existe." });
        }

        return Ok(result);
    }
}