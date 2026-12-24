using RabbitMQ.Client;
using TicketBooking.Infrastructure.Messaging;

namespace TicketBooking.Worker.Messaging;

public static class RabbitTopology
{
    public const string Exchange = "ticketbooking";
    public const string TicketQueue = "ticket-generation";
    public const string EmailQueue = "email-notifications";

    public static async Task DeclareAsync(IChannel channel, CancellationToken ct)
    {
        await channel.ExchangeDeclareAsync(Exchange, ExchangeType.Direct, durable: true, cancellationToken: ct);
        await DeclareQueueAsync(channel, TicketQueue, nameof(PaymentSucceeded), ct);
        await DeclareQueueAsync(channel, EmailQueue, nameof(TicketsIssued), ct);
    }

    private static async Task DeclareQueueAsync(
        IChannel channel, string queue, string routingKey, CancellationToken ct)
    {
        var deadQueue = $"{queue}.dead";
        await channel.QueueDeclareAsync(deadQueue, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: ct);
        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = "",
                ["x-dead-letter-routing-key"] = deadQueue
            }, cancellationToken: ct);
        await channel.QueueBindAsync(queue, Exchange, routingKey, cancellationToken: ct);
    }
}