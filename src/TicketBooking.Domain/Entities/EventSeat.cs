using TicketBooking.Domain.Entities.BaseEntities;
using TicketBooking.Domain.Enums;

namespace TicketBooking.Domain.Entities;

public class EventSeat : BaseEntity
{
    public Guid EventId { get; set; }
    public Guid SeatId { get; set; }
    public decimal Price { get; set; }
    public EventSeatStatus Status { get; set; }
    public Guid BookingId { get; set; }
}