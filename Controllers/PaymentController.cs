using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentApi.Services;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;

namespace PaymentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IPaymentService _payment;
    public record PaymentRequest(string Amount);

    public PaymentController(IAuthService auth, IPaymentService payment)
    {
        _auth = auth;
        _payment = payment;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> MakePayment([FromBody] PaymentRequest req)
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var jti = jwt.Id;

        var user = await _auth.ValidateTokenSessionAsync(jti);
        if (user == null) return Unauthorized();

        if (!decimal.TryParse(req.Amount?.Replace(",", "."),
           NumberStyles.Any,
           CultureInfo.InvariantCulture,
           out decimal parsedAmount))
        {
            return BadRequest(new { error = "Invalid amount format" });
        }

        if (parsedAmount <= 0)
        {
            return BadRequest(new { error = "Amount must be greater than zero" });
        }

        var (ok, error, payment) = await _payment.MakePaymentAsync(user.Id, parsedAmount);
        if (!ok) return BadRequest(new { error });

        return Ok(new { paymentId = payment!.Id, newBalance = user.Balance });
    }
}