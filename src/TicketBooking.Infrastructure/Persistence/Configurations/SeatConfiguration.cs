using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<Seat>
{
    public void Configure(EntityTypeBuilder<Seat> builder)
    {
        builder.HasIndex(p => new { p.RowId, p.Number }).IsUnique();
        builder.HasOne<Row>()
            .WithMany()
            .HasForeignKey(p => p.RowId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}