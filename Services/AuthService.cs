using Microsoft.EntityFrameworkCore;
using PaymentApi.Data;
using PaymentApi.Models;

namespace PaymentApi.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtService _jwt;

    // brute-force lockout settings
    private const int MaxFailed = 5;
    private static readonly TimeSpan LockoutSpan = TimeSpan.FromMinutes(15);

    public AuthService(AppDbContext db, IJwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    public async Task<(bool ok, string? token, string? error)> LoginAsync(string username, string password)
    {
        var fl = await _db.FailedLogins.FirstOrDefaultAsync(f => f.Username == username);
        if (fl != null && fl.Count >= MaxFailed && DateTime.UtcNow - fl.LastAttempt < LockoutSpan)
        {
            return (false, null, "Account locked due to multiple failed attempts. Try later.");
        }

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            if (fl == null)
            {
                fl = new FailedLogin { Username = username, Count = 1, LastAttempt = DateTime.UtcNow };
                _db.FailedLogins.Add(fl);
            }
            else
            {
                fl.Count += 1;
                fl.LastAttempt = DateTime.UtcNow;
                _db.FailedLogins.Update(fl);
            }
            await _db.SaveChangesAsync();
            return (false, null, "Invalid username or password");
        }

        // success -> clear failed attempts
        if (fl != null) { _db.FailedLogins.Remove(fl); await _db.SaveChangesAsync(); }

        var token = _jwt.GenerateToken(user.Id, user.Username, out var jti);

        // store session to allow logout / invalidation
        var session = new Session { UserId = user.Id, Jti = jti, ExpiresAt = DateTime.UtcNow.AddMinutes(120), Revoked = false };
        _db.Sessions.Add(session);
        await _db.SaveChangesAsync();

        return (true, token, null);
    }

    public async Task<bool> LogoutAsync(string jti)
    {
        var s = await _db.Sessions.FirstOrDefaultAsync(x => x.Jti == jti && !x.Revoked);
        if (s == null) return false;
        s.Revoked = true;
        _db.Sessions.Update(s);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<User?> ValidateTokenSessionAsync(string jti)
    {
        var session = await _db.Sessions.FirstOrDefaultAsync(s =>
            s.Jti == jti &&
            !s.Revoked &&
            s.ExpiresAt > DateTime.UtcNow);

        if (session == null) return null;

        var user = await _db.Users.FindAsync(session.UserId);
        return user;
    }
}