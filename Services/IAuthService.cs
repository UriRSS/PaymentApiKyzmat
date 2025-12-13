using PaymentApi.Models;

namespace PaymentApi.Services;

public interface IAuthService
{
    Task<(bool ok, string? token, string? error)> LoginAsync(string username, string password);
    Task<bool> LogoutAsync(string jti);
    Task<User?> ValidateTokenSessionAsync(string jti);
}