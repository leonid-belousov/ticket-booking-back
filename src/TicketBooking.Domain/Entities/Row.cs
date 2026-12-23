using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class Row : BaseEntity
{
    public Guid VenueId { get; set; }
    public int Number { get; set; }
}