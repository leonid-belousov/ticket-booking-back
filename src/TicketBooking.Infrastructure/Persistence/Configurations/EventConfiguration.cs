using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.Property(p => p.Name).HasMaxLength(200);
        builder.HasOne<Venue>()
            .WithMany()
            .HasForeignKey(p => p.VenueId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}