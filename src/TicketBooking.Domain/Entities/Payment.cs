using TicketBooking.Domain.Entities.BaseEntities;
using TicketBooking.Domain.Enums;
using TicketBooking.Domain.Exceptions;

namespace TicketBooking.Domain.Entities;

public class Payment : BaseEntity
{
    private Payment()
    {
    }

    public Payment(Guid bookingId, decimal amount, string currency, Guid idempotencyKey, DateTimeOffset now)
    {
        if (amount <= 0)
        {
            throw new DomainException("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new DomainException("Currency must be provided.");
        }

        if (idempotencyKey == Guid.Empty)
        {
            throw new DomainException("Idempotency key must be provided.");
        }

        BookingId = bookingId;
        Amount = amount;
        Currency = currency.ToUpperInvariant();
        IdempotencyKey = idempotencyKey;
        Status = PaymentStatus.Pending;
        CreatedAt = now;
    }

    public Guid BookingId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public PaymentStatus Status { get; private set; }
    public Guid IdempotencyKey { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void MarkSucceeded() => ChangeFromPending(PaymentStatus.Succeeded);
    public void MarkFailed() => ChangeFromPending(PaymentStatus.Failed);
    public void MarkCancelled() => ChangeFromPending(PaymentStatus.Cancelled);

    private void ChangeFromPending(PaymentStatus paymentStatus)
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new DomainException("Payment status can only be changed from Pending.");
        }

        Status = paymentStatus;
    }
}