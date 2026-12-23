using Microsoft.AspNetCore.Mvc;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.API.Controllers;

[ApiController]
[Route("api/bookings/{bookingId:guid}/payments")]
public class PaymentsController(PaymentService payments) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Pay(
        Guid bookingId,
        [FromHeader(Name = "Idempotency-Key")] Guid key,
        [FromQuery] bool similateFailure,
        CancellationToken ct)
    {
        try
        {
            var p = await payments.PayAsync(bookingId, key, similateFailure, ct);
            return Ok(new { p.Id, p.Amount, p.Currency, Status = p.Status.ToString() });
        }
        catch (DomainException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}