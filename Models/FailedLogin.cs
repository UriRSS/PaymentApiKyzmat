namespace PaymentApi.Models;

public class FailedLogin
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public int Count { get; set; }
    public DateTime LastAttempt { get; set; }
}