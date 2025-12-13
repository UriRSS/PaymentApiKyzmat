using System.ComponentModel.DataAnnotations;

namespace PaymentApi.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    public decimal Balance { get; set; } = 0m;
}