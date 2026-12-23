using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class RowConfiguration : IEntityTypeConfiguration<Row>
{
    public void Configure(EntityTypeBuilder<Row> builder)
    {
        builder.HasIndex(p => new { p.VenueId, p.Number }).IsUnique();
        builder.HasOne<Venue>()
            .WithMany()
            .HasForeignKey(p => p.VenueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}