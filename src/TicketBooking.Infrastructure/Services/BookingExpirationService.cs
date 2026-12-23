using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Enums;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Infrastructure.Services;

public class BookingExpirationService(AppDbContext db)
{
    public async Task<int> ExpireAsync(CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var ids = await db.Bookings
            .Where(p => p.Status == BookingStatus.Pending && p.ExpiresAt <= now)
            .Select(p => p.Id)
            .Take(100)
            .ToListAsync(ct);

        var expired = 0;
        foreach (var id in ids)
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);

            var updated = await db.Bookings
                .Where(p => p.Id == id && p.Status == BookingStatus.Pending)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(p => p.Status, BookingStatus.Expired), ct);

            if (updated == 0) continue;

            await db.EventSeats
                .Where(p => p.BookingId == id && p.Status == EventSeatStatus.Held)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(p => p.Status, EventSeatStatus.Available)
                    .SetProperty(p => p.BookingId, (Guid?)null), ct);

            await transaction.CommitAsync(ct);
            expired++;
        }

        return expired;
    }
}