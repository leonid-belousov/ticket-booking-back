using System.Text;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.Worker.Messaging;

public class OutboxPublisher(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<OutboxPublisher> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(configuration.GetConnectionString("RabbitMq")!)
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var connection = await factory.CreateConnectionAsync(stoppingToken);
                await using var channel = await connection.CreateChannelAsync(
                    new CreateChannelOptions(true, true), stoppingToken);
                await RabbitTopology.DeclareAsync(channel, stoppingToken);

                while (!stoppingToken.IsCancellationRequested)
                {
                    await PublishPendingAsync(channel, stoppingToken);
                    await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Publisher failed, retrying");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task PublishPendingAsync(IChannel channel, CancellationToken stoppingToken)
    {
        using var scope = scopes.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var messages = await db.OutboxMessages
            .Where(p => p.ProcessedAt == null)
            .OrderBy(p => p.OccurredAt)
            .Take(50)
            .ToListAsync(stoppingToken);

        foreach (var message in messages)
        {
            await channel.BasicPublishAsync(
                RabbitTopology.Exchange, message.Type, mandatory: true,
                new BasicProperties
                {
                    Persistent = true,
                    MessageId = message.Id.ToString()
                },
                Encoding.UTF8.GetBytes(message.Payload), stoppingToken);

            message.ProcessedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(stoppingToken);
        }
    }
}