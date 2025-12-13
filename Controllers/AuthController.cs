using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentApi.Services;
using System.IdentityModel.Tokens.Jwt;

namespace PaymentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var (ok, token, error) = await _auth.LoginAsync(req.Username, req.Password);
        if (!ok) return BadRequest(new { error });
        return Ok(new { token });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var authHeader = HttpContext.Request.Headers["Authorization"].ToString();
        if (string.IsNullOrEmpty(authHeader)) return BadRequest();
        var token = authHeader.Replace("Bearer ", "");
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);
        var jti = jwt.Id;
        var res = await _auth.LogoutAsync(jti);
        if (!res) return BadRequest(new { error = "Session not found or already logged out" });
        return Ok(new { result = "Logged out" });
    }
}

public record LoginRequest(string Username, string Password);