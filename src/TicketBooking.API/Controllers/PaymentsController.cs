using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketBooking.API.Auth;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.API.Controllers;

[ApiController]
[Route("api/bookings/{bookingId:guid}/payments")]
public class PaymentsController(PaymentService payments) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Pay(
        Guid bookingId,
        [FromHeader(Name = "Idempotency-Key")] Guid key,
        [FromQuery] bool similuteFailure,
        CancellationToken ct)
    {
        try
        {
            var p = await payments.PayAsync(User.GetUserId(), bookingId, key, similuteFailure, ct);
            return Ok(new { p.Id, p.Amount, p.Currency, Status = p.Status.ToString() });
        }
        catch (DomainException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}