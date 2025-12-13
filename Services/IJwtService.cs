namespace PaymentApi.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string username, out string jti);
}