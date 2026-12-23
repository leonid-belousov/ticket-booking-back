using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Domain.Entities;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.Property(p => p.QrCode).HasMaxLength(200);
        builder.HasIndex(p => p.QrCode).IsUnique();
        builder.HasIndex(p => p.BookingItemId).IsUnique();

        builder.HasOne<BookingItem>()
            .WithMany()
            .HasForeignKey(p => p.BookingItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}