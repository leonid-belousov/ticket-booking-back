using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using TicketBooking.Infrastructure.Messaging;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.Worker.Messaging;

public class TicketConsumer(
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger<TicketConsumer> logger) : BackgroundService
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
                await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
                await RabbitTopology.DeclareAsync(channel, stoppingToken);
                await channel.BasicQosAsync(0, 1, false, stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (_, ea) =>
                {
                    try
                    {
                        var message = JsonSerializer.Deserialize<PaymentSucceeded>(ea.Body.Span)!;

                        using var scope = scopes.CreateScope();
                        await scope.ServiceProvider.GetRequiredService<TicketService>()
                            .IssueAsync(message.BookingId, stoppingToken);

                        await channel.BasicAckAsync(ea.DeliveryTag, false, stoppingToken);
                        logger.LogInformation("Tickets issued: {Id}", message.BookingId);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Message processing failed");
                        await channel.BasicNackAsync(ea.DeliveryTag, false, !ea.Redelivered, stoppingToken);
                    }
                };

                await channel.BasicConsumeAsync(RabbitTopology.Queue, false, consumer, stoppingToken);
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Consumer, failed, retrying");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}