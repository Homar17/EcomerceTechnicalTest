using MediatR;
namespace TechnicalTest.Application.Customers.Commands.CreateCustomer;
public record CreateCustomerCommand(string Name, string Email) : IRequest<int>;