using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Infrastructure.Messaging;

public record PaymentSucceeded(Guid BookingId, Guid PaymentId);

public class OutboxMessage : BaseEntity
{
    public string Type { get; set; } = null!;
    public string Payload { get; set; } = null!;
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }
}