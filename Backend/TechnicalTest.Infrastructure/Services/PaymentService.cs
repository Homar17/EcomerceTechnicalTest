using TechnicalTest.Application.Common.Interfaces;

namespace TechnicalTest.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    public async Task<PaymentResult> ProcessPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken = default)
    {
        await Task.Delay(800, cancellationToken);

        // Regla de simulación: Montos mayores a $10,000 requieren aprobación manual (falla simulación)
        if (amount > 10000)
        {
            return new PaymentResult(false, Guid.NewGuid().ToString(), "Fondos insuficientes o límite excedido.");
        }

        // Simulación aleatoria basada en porcentaje de éxito
        var isApproved = Random.Shared.Next(1, 100) <= 85;

        if (isApproved)
        {
            return new PaymentResult(true, Guid.NewGuid().ToString(), "Pago aprobado exitosamente.");
        }

        return new PaymentResult(false, Guid.NewGuid().ToString(), "La tarjeta fue rechazada por el banco emisor.");
    }
}