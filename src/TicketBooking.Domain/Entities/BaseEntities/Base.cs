namespace TicketBooking.Domain.Entities.BaseEntities;

public class BaseEntity
{
    public Guid Id { get; } = Guid.NewGuid();
}