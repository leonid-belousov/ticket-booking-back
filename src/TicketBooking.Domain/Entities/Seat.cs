using TicketBooking.Domain.Entities.BaseEntities;

namespace TicketBooking.Domain.Entities;

public class Seat : BaseEntity
{
    public Guid RowId { get; set; }
    public int Number { get; set; }
}