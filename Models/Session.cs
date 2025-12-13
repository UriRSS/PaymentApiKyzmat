using System.ComponentModel.DataAnnotations;

namespace PaymentApi.Models;

public class Session
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Jti { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool Revoked { get; set; } = false;
}