using PaymentApi.Models;

namespace PaymentApi.Services;

public interface IPaymentService
{
    Task<(bool ok, string? error, Payment? payment)> MakePaymentAsync(int userId, decimal amount);
}