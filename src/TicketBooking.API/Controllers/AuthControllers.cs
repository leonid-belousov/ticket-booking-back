using Microsoft.AspNetCore.Mvc;
using TicketBooking.API.Auth;
using TicketBooking.Domain.Exceptions;

namespace TicketBooking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthControllers(AuthService auth) : ControllerBase
{
    [HttpPost("sign-up")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(new { token = await auth.RegisterAsync(request, ct) });
        }
        catch (DomainException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }

    [HttpPost("sign-in")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var token = await auth.LoginAsync(request, ct);
        return token is null
            ? Unauthorized(new { error = "Invalid email or password" })
            : Ok(new { token });
    }
}