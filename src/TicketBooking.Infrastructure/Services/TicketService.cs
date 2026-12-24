using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;
using TicketBooking.Infrastructure.Messaging;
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

        if (itemIds.Count == 0) return;

        db.Tickets.AddRange(itemIds.Select(p => new Ticket()
        {
            BookingItemId = p,
            QrCode = Guid.NewGuid().ToString("N")
        }));

        db.OutboxMessages.Add(new OutboxMessage()
        {
            Type = nameof(TicketsIssued),
            Payload = JsonSerializer.Serialize(new TicketsIssued(bookingId)),
            OccurredAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync(ct);
    }
}