using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class Event : BaseEntity
{
    public Guid VenueId { get; set; }
    public string Name { get; set; } = null!;
    public DateTimeOffset StartsAt { get; set; }
    public int? MinAge { get; set; }
}