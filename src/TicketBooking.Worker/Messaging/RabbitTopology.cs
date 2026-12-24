using RabbitMQ.Client;

namespace TicketBooking.Worker.Messaging;

public static class RabbitTopology
{
    public const string Exchange = "ticketbooking";
    public const string Queue = "ticket-generation";
    private const string DeadQueue = "ticket-generation.dead";

    public static async Task DeclareAsync(IChannel channel, CancellationToken ct)
    {
        await channel.ExchangeDeclareAsync(Exchange, ExchangeType.Direct, durable: true, cancellationToken: ct);
        await channel.QueueDeclareAsync(DeadQueue, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: ct);
        await channel.QueueDeclareAsync(Queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = DeadQueue
            }, cancellationToken: ct);
        await channel.QueueBindAsync(Queue, Exchange, "PaymentSucceeded",
            cancellationToken: ct);
    }
}