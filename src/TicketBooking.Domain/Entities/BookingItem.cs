using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class BookingItem : BaseEntity
{
    public Guid BookingId { get; set; }
    public Guid EventSeatId { get; set; }
    public decimal Price { get; set; }
}