using PaymentApi.Models;

namespace PaymentApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            var password = "password123";
            var pwdHash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Username = "testuser",
                PasswordHash = pwdHash,
                Balance = 8.00m
            };
            db.Users.Add(user);
            db.SaveChanges();
        }
    }
}