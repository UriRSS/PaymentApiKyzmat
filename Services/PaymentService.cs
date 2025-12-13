using Microsoft.EntityFrameworkCore;
using PaymentApi.Data;
using PaymentApi.Models;

namespace PaymentApi.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _db;

    public PaymentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool ok, string? error, Payment? payment)> MakePaymentAsync(int userId, decimal amount)
    {

        using var tx = await _db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var user = await _db.Users.Where(u => u.Id == userId).FirstOrDefaultAsync();
        if (user == null) return (false, "User not found", null);

        if (user.Balance < amount)
        {
            return (false, "Insufficient balance", null);
        }

        user.Balance = Decimal.Round(user.Balance - amount, 2, MidpointRounding.AwayFromZero);
        _db.Users.Update(user);

        var payment = new Payment { UserId = userId, Amount = amount, CreatedAt = DateTime.UtcNow };
        _db.Payments.Add(payment);

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return (true, null, payment);
    }
}