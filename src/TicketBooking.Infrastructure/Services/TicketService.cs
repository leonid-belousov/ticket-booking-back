using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Infrastructure.Services;

public class TicketService(AppDbContext db)
{
    public async Task IssueAsync(Guid bookingId, CancellationToken ct)
    {
        var itemIds = await db.BookingItems
            .Where(p => p.BookingId == bookingId
                        && !db.Tickets.Any(o => o.BookingItemId == p.Id))
            .Select(p => p.Id)
            .ToListAsync(ct);

        db.Tickets.AddRange(itemIds.Select(p => new Ticket()
        {
            BookingItemId = p,
            QrCode = Guid.NewGuid().ToString("N")
        }));
        await db.SaveChangesAsync(ct);
    }
}