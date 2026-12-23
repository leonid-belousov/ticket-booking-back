using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class BookingItemConfiguration : IEntityTypeConfiguration<BookingItem>
{
    public void Configure(EntityTypeBuilder<BookingItem> builder)
    {
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.HasIndex(p => new { p.BookingId, p.EventSeatId }).IsUnique();

        builder.HasOne<Booking>()
            .WithMany()
            .HasForeignKey(p => p.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<EventSeat>()
            .WithMany()
            .HasForeignKey(p => p.EventSeatId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}