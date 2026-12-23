using TicketBooking.Infrastructure;
using TicketBooking.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<ExpiredBookingsWorker>();

var host = builder.Build();
host.Run();