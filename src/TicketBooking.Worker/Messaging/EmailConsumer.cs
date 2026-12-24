using TicketBooking.Infrastructure.Messaging;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.Worker.Messaging;

public class EmailConsumer(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<EmailConsumer> logger)
    : RabbitConsumer<TicketsIssued>(RabbitTopology.EmailQueue, scopes, configuration, logger)
{
    protected override Task HandleAsync(IServiceProvider services, TicketsIssued message, CancellationToken ct)
    {
        return services.GetRequiredService<TicketEmailService>().SendAsync(message.BookingId, ct);
    }
}