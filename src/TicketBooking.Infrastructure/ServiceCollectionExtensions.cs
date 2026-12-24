using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketBooking.Infrastructure.Persistence;
using TicketBooking.Infrastructure.Services;

namespace TicketBooking.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("TicketBookingDb")));

        services.AddScoped<BookingService>();
        services.AddScoped<BookingExpirationService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<TicketService>();
        services.AddScoped<TicketEmailService>();
        return services;
    }
}