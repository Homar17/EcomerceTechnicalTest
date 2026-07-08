namespace TechnicalTest.Application.Common.Interfaces;

public interface IPaymentService
{
    Task<PaymentResult> ProcessPaymentAsync(int customerId, decimal amount, CancellationToken cancellationToken = default);
}

public record PaymentResult(bool IsSuccess, string TransactionId, string Message);