using TicketBooking.Domain.Entities.BaseEntities;
using TicketBooking.Domain.Enums;
using TicketBooking.Domain.Exceptions;

namespace TicketBooking.Domain.Entities;

public class Booking : BaseEntity
{
    private Booking()
    {
    }

    public Booking(Guid userId, DateTimeOffset now, TimeSpan lifetime)
    {
        if (lifetime <= TimeSpan.Zero)
        {
            throw new DomainException("Lifetime must be greater than zero.");
        }

        UserId = userId;
        Status = BookingStatus.Pending;
        CreatedAt = now;
        ExpiresAt = now.Add(lifetime);
    }

    public Guid UserId { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset ExpiresAt { get; private set; }

    public void MarkPaid(DateTimeOffset now)
    {
        EnsurePending();
        if (now >= ExpiresAt)
        {
            throw new DomainException("Booking has expired.");
        }

        Status = BookingStatus.Paid;
    }

    public void Expire(DateTimeOffset now)
    {
        EnsurePending();
        if (now < ExpiresAt)
        {
            throw new DomainException("Booking has not expired yet.");
        }

        Status = BookingStatus.Expired;
    }

    public void Cancel()
    {
        EnsurePending();
        Status = BookingStatus.Cancelled;
    }

    private void EnsurePending()
    {
        if (Status != BookingStatus.Pending)
        {
            throw new DomainException("Booking is not pending.");
        }
    }
}