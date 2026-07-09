using MediatR;
using Microsoft.AspNetCore.Mvc;
using TechnicalTest.Application.Customers.Commands.CreateCustomer;

namespace TechnicalTest.WebApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerCommand command)
    {
        var customerId = await _mediator.Send(command);
        return Created($"/api/v1/customers/{customerId}", new { Message = "Cliente registrado exitosamente", CustomerId = customerId });
    }
}