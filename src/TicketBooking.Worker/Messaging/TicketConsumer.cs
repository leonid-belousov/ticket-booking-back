using TicketBooking.Infrastructure.Messaging;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.Worker.Messaging;

public class TicketConsumer(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<TicketConsumer> logger)
    : RabbitConsumer<PaymentSucceeded>(RabbitTopology.TicketQueue, scopes, configuration, logger)
{
    protected override Task HandleAsync(IServiceProvider services, PaymentSucceeded message, CancellationToken ct) =>
        services.GetRequiredService<TicketService>().IssueAsync(message.BookingId, ct);
}