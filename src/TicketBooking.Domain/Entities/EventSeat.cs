using TicketBooking.Domain.Entities.BaseEntities;
using TicketBooking.Domain.Enums;
using TicketBooking.Domain.Exceptions;

namespace TicketBooking.Domain.Entities;

public class EventSeat : BaseEntity
{
    private EventSeat()
    {
    }

    public EventSeat(Guid eventId, Guid seatId, decimal price)
    {
        if (price <= 0)
        {
            throw new DomainException("Price must be greater than zero.");
        }

        EventId = eventId;
        SeatId = seatId;
        Price = price;
        Status = EventSeatStatus.Available;
    }

    public Guid EventId { get; private set; }
    public Guid SeatId { get; private set; }
    public decimal Price { get; private set; }
    public EventSeatStatus Status { get; private set; }
    public Guid? BookingId { get; private set; }


    public void Hold(Guid bookingId)
    {
        if (Status != EventSeatStatus.Available)
        {
            throw new DomainException("Seat is not available for booking.");
        }

        Status = EventSeatStatus.Held;
        BookingId = bookingId;
    }

    public void Release(Guid bookingId)
    {
        EnsureHeld();

        Status = EventSeatStatus.Available;
        BookingId = null;
    }

    public void MarkSold(Guid bookingId)
    {
        EnsureHeld();
        Status = EventSeatStatus.Sold;
    }

    private void EnsureHeld()
    {
        if (Status != EventSeatStatus.Held)
        {
            throw new DomainException("Seat is not available for booking.");
        }
    }
}