using TicketBooking.Infrastructure;
using TicketBooking.Worker;
using TicketBooking.Worker.Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<ExpiredBookingsWorker>();
builder.Services.AddHostedService<OutboxPublisher>();
builder.Services.AddHostedService<TicketConsumer>();

var host = builder.Build();
host.Run();