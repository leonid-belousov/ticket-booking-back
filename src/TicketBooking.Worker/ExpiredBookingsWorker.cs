using TicketBooking.Infrastructure.Services;

namespace TicketBooking.Worker;

public class ExpiredBookingsWorker(
    IServiceScopeFactory scopes,
    ILogger<ExpiredBookingsWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = scopes.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<BookingExpirationService>();

                var count = await service.ExpireAsync(stoppingToken);
                if (count > 0)
                    logger.LogInformation("Expired bookings: {Count}", count);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Failed to expire bookings");
            }
        }
    }
}