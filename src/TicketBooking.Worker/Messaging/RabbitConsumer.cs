using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace TicketBooking.Worker.Messaging;

public abstract class RabbitConsumer<TMessage>(
    string queue,
    IServiceScopeFactory scopes,
    IConfiguration configuration,
    ILogger logger) : BackgroundService
{
    protected abstract Task HandleAsync(IServiceProvider services, TMessage message, CancellationToken ct);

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
                consumer.ReceivedAsync += (_, ea) => ProcessAsync(channel, ea, stoppingToken);

                await channel.BasicConsumeAsync(queue, false, consumer, stoppingToken);
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Consumer failed, retrying");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }

    private async Task ProcessAsync(IChannel channel, BasicDeliverEventArgs ea, CancellationToken ct)
    {
        try
        {
            var message = JsonSerializer.Deserialize<TMessage>(ea.Body.Span)
                          ?? throw new JsonException("Empty message");

            using var scope = scopes.CreateScope();
            await HandleAsync(scope.ServiceProvider, message, ct);

            await channel.BasicAckAsync(ea.DeliveryTag, false, ct);
            logger.LogInformation("Processed: {Message}", message);
        }
        catch (JsonException ex)
        {
            // сломанное сообщение повтор не исправит: сразу в dead-очередь
            logger.LogError(ex, "Invalid message");
            await channel.BasicNackAsync(ea.DeliveryTag, false, false, ct);
        }
        catch (Exception ex)
        {
            // временный сбой: ждём и возвращаем в очередь
            logger.LogError(ex, "Message processing failed, retrying");
            await Task.Delay(TimeSpan.FromSeconds(5), ct);
            await channel.BasicNackAsync(ea.DeliveryTag, false, true, ct);
        }
    }
}