using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;
using TicketBooking.Domain.Enums;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Infrastructure.Services;

public class BookingService(AppDbContext db)
{
    public async Task<Booking> CreateAsync(Guid userId, Guid eventId,
        Guid[] eventSeatIds, CancellationToken ct)
    {
        var ids = eventSeatIds.Distinct().ToArray();
        if (ids.Length == 0)
            throw new DomainException("No seats selected");

        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var booking = new Booking(userId, DateTimeOffset.UtcNow, TimeSpan.FromMinutes(10));
        db.Bookings.Add(booking);
        await db.SaveChangesAsync(ct);

        var updated = await db.EventSeats
            .Where(p => ids.Contains(p.Id)
                        && p.EventId == eventId
                        && p.Status == EventSeatStatus.Available)
            .ExecuteUpdateAsync(set => set
                    .SetProperty(p => p.Status, EventSeatStatus.Held)
                    .SetProperty(p => p.BookingId, (Guid?)booking.Id),
                ct);

        if (updated != ids.Length)
            throw new DomainException("Some seats are not available");

        var seats = await db.EventSeats.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(ct);

        db.BookingItems.AddRange(seats.Select(p => new BookingItem()
        {
            BookingId = booking.Id,
            EventSeatId = p.Id,
            Price = p.Price
        }));
        
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);


        return booking;
    }
}