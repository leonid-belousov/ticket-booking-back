using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketBooking.Infrastructure.Messaging;

namespace TicketBooking.Infrastructure.Persistence.Configurations;

public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.Property(p => p.Type).HasMaxLength(100);
        builder.Property(p => p.Payload).HasColumnType("jsonb");
        builder.HasIndex(p => p.ProcessedAt);
    }
}