using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketBooking.API.Auth;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Persistence;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.API.Controllers;

public record CreateBookingRequest(Guid EventId, Guid[] EventSeatIds);

[ApiController]
[Route("api/[controller]")]
public class BookingsController(AppDbContext db, BookingService bookings) : ControllerBase
{
    [HttpGet("events/{eventId:guid}/seats")]
    public async Task<IActionResult> GetSeats(Guid eventId, CancellationToken ct)
    {
        return Ok(await db.EventSeats.AsNoTracking()
            .Where(p => p.EventId == eventId)
            .Select(p => new
            {
                p.Id,
                p.Price,
                Status = p.Status.ToString()
            })
            .ToListAsync(ct)
        );
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request, CancellationToken ct)
    {
        try
        {
            var booking = await bookings.CreateAsync(
                User.GetUserId(), request.EventId, request.EventSeatIds, ct);
            return Ok(new { booking.Id, booking.ExpiresAt });
        }
        catch (DomainException ex)
        {
            return Conflict(new { error = ex.Message });
        }
    }
}