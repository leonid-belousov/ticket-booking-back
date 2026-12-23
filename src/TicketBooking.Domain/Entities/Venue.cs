using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class Venue : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
}