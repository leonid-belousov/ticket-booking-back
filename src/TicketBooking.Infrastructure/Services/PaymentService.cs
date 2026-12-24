using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TicketBooking.Domain.Entities;
using TicketBooking.Domain.Enums;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Messaging;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Infrastructure.Services;

public class PaymentService(AppDbContext db)
{
    public async Task<Payment> PayAsync(Guid userId, Guid bookingId, Guid key, bool simulateFailure,
        CancellationToken ct)
    {
        if (!await db.Bookings.AnyAsync(p => p.Id == bookingId && p.UserId == userId, ct))
        {
            throw new DomainException("Booking not found");
        }

        var existing = await FindAsync(bookingId, key, ct);
        if (existing is not null) return existing;

        var now = DateTimeOffset.UtcNow;
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var locked = await db.Bookings
            .Where(p => p.Id == bookingId
                        && p.Status == BookingStatus.Pending
                        && p.ExpiresAt >= now)
            .ExecuteUpdateAsync(set => set
                .SetProperty(p => p.Status,
                    simulateFailure ? BookingStatus.Pending : BookingStatus.Paid), ct);

        if (locked == 0)
        {
            return await FindAsync(bookingId, key, ct) ?? throw new DomainException("Booking cannot be paid");
        }

        var amount = await db.BookingItems
            .Where(p => p.BookingId == bookingId)
            .SumAsync(p => p.Price, ct);

        var payment = new Payment(bookingId, amount, "RUB", key, now);
        db.Payments.Add(payment);

        if (simulateFailure)
        {
            payment.MarkFailed();
        }
        else
        {
            payment.MarkSucceeded();

            await db.EventSeats
                .Where(p => p.BookingId == bookingId && p.Status == EventSeatStatus.Held)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(p => p.Status, EventSeatStatus.Sold), ct);

            db.OutboxMessages.Add(new OutboxMessage()
            {
                Type = nameof(PaymentSucceeded),
                Payload = JsonSerializer.Serialize(new PaymentSucceeded(bookingId, payment.Id)),
                OccurredAt = now
            });
        }

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return payment;
    }

    private async Task<Payment?> FindAsync(Guid bookingId, Guid key, CancellationToken ct)
    {
        var payment = await db.Payments.AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdempotencyKey == key, ct);

        if (payment is not null && payment.BookingId != bookingId)
            throw new DomainException("Idempotency key is already used");

        return payment;
    }
}