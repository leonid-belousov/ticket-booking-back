using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class Ticket : BaseEntity
{
    public Guid BookingItemId { get; set; }
    public string QrCode { get; set; } = null!;
}